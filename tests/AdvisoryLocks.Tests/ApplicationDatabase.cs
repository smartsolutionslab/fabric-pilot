using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;
using Aspire.Hosting.Dotnet;
using Aspire.Hosting.Testing;

[assembly: AssemblyFixture(typeof(FabricPilot.AdvisoryLocks.Tests.ApplicationDatabase))]

namespace FabricPilot.AdvisoryLocks.Tests;

/// <summary>
/// The AppHost's database alone, on an empty container, started once per test run: the pgvector image, migrated by the
/// MigrationRunner as before the host starts, so every module's vector table exists. Besides them only the blob storage
/// emulator the runner waits for, to migrate attachments in: no host, no model.
/// </summary>
public sealed class ApplicationDatabase : IAsyncLifetime
{
    private const string MigrationRunner = "migrations";

    private static readonly TimeSpan StartupTimeout = TimeSpan.FromMinutes(5);

    private DistributedApplication? app;

    private string? connectionString;

    public string ConnectionString => connectionString ?? throw new InvalidOperationException("The database has not started.");

    public async ValueTask InitializeAsync()
    {
        using var timeout = new CancellationTokenSource(StartupTimeout);
        var builder = await DistributedApplicationTestingBuilder.CreateAsync<Projects.AppHost>(timeout.Token);

        var postgres = builder.Resources.OfType<PostgresServerResource>().Single(resource => resource.Name == "postgres");
        HashSet<IResource> database =
        [
            postgres,
            postgres.PasswordParameter,
            .. builder.Resources.OfType<PostgresDatabaseResource>().Where(resource => resource.Parent == postgres),
            .. builder.Resources.Where(resource => resource.Name == MigrationRunner),
        ];
        if (postgres.UserNameParameter is { } user)
        {
            database.Add(user);
        }

        // Only what runs a process of its own, and the parameters, are removed: the blob storage emulator the runner
        // waits for is an Azure resource, which starts through Azure's provisioning resources and needs them kept.
        // Aspire builds every AddDotnetProject project in one build resource of its own (__dotnet-project-build) that a
        // migration run waits for; it stays too, or the run waits for a build that never starts.
        foreach (var resource in builder.Resources
            .Where(resource => !database.Contains(resource)
                && resource is ContainerResource or DotnetProjectResource or ExecutableResource or ParameterResource
                && !resource.Name.StartsWith(
                    "__dotnet-project-build",
                    StringComparison.Ordinal))
            .ToList())
        {
            builder.Resources.Remove(resource);
        }

        // Tests start from an empty container: never a developer's data, never a password a volume remembers.
        foreach (var resource in builder.Resources)
        {
            foreach (var volume in resource.Annotations.OfType<ContainerMountAnnotation>().Where(mount => mount.Type == ContainerMountType.Volume).ToList())
            {
                resource.Annotations.Remove(volume);
            }
        }

        app = await builder.BuildAsync(timeout.Token);
        await app.StartAsync(timeout.Token);
        var finished = await app.ResourceNotifications.WaitForResourceAsync(
            MigrationRunner,
            resourceEvent => KnownResourceStates.TerminalStates.Contains(resourceEvent.Snapshot.State?.Text),
            timeout.Token);
        if (finished.Snapshot.ExitCode != 0)
        {
            throw new InvalidOperationException($"The MigrationRunner ended {finished.Snapshot.State?.Text} with exit code {finished.Snapshot.ExitCode}.");
        }

        connectionString = await app.GetConnectionStringAsync("database", timeout.Token)
            ?? throw new InvalidOperationException("The AppHost's database has no connection string.");
    }

    public async ValueTask DisposeAsync()
    {
        if (app is not null)
        {
            await app.DisposeAsync();
        }
    }
}
