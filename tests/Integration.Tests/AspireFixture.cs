using System.Diagnostics;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;
using Aspire.Hosting.Dotnet;
using Aspire.Hosting.Testing;
using Microsoft.Extensions.Diagnostics.HealthChecks;

[assembly: AssemblyFixture(typeof(FabricPilot.Integration.Tests.AspireFixture))]

namespace FabricPilot.Integration.Tests;

/// <summary>The whole application, started once per test run on empty containers.</summary>
public sealed class AspireFixture : IAsyncLifetime
{
    /// <summary>The one user the authenticating SMTP server (<see cref="AuthenticatingSmtp"/>) accepts mail from.</summary>
    public const string SmtpUserName = "portal";

    /// <summary>That user's password: a test's own, not a secret.</summary>
    public const string SmtpPassword = "correct-horse";

    /// <summary>
    /// A second Mailpit, only in the tests, that accepts mail only from a signed-in client, as most providers do. The
    /// AppHost's Mailpit stays open: Keycloak and local runs send to it without credentials.
    /// </summary>
    public const string AuthenticatingSmtp = "smtp-authenticating";

    // Twice the start-up measured on fabric's profile CI when this limit was set (profile-saas-services-vue, an edge and
    // two services; fabric #872, on Aspire 13). Aspire 17 builds every project once at start, which takes seconds when
    // the projects are already built (fabric #895). A project with more services starts more projects and may need
    // more: the fixture writes each start-up's time to the test output, so the log shows how close a run came to this
    // limit.
    private static readonly TimeSpan StartupTimeout = TimeSpan.FromSeconds(138);

    private DistributedApplication? app;

    private readonly FakeEmbeddingsServer embeddings = new();

    /// <summary>
    /// The host's model, embeddings and chat on one endpoint: a stand-in on this machine, which a test can hold an
    /// embeddings answer back from and give a chat answer.
    /// </summary>
    public FakeEmbeddingsServer Embeddings => embeddings;

    public DistributedApplication App => app ?? throw new InvalidOperationException("The application has not started.");

    public async ValueTask InitializeAsync()
    {
        var startup = Stopwatch.StartNew();
        using var timeout = new CancellationTokenSource(StartupTimeout);
        IDistributedApplicationTestingBuilder builder;
        try
        {
            builder = await DistributedApplicationTestingBuilder.CreateAsync<Projects.AppHost>(timeout.Token);
        }
        catch (OperationCanceledException stalled) when (timeout.IsCancellationRequested)
        {
            throw Stalled("It was still creating the AppHost's builder.", stalled);
        }

        // Tests start from empty containers: never a developer's data, never a password a volume remembers.
        foreach (var resource in builder.Resources)
        {
            // Nor is there a dashboard, so nothing answers the OTLP endpoint Aspire still gives every project. With it,
            // a stopped host retries its last export for about ten seconds; without it, ServiceDefaults adds no exporter.
            if (resource is DotnetProjectResource project)
            {
                builder.CreateResourceBuilder(project)
                    .WithEnvironment(context => context.EnvironmentVariables.Remove("OTEL_EXPORTER_OTLP_ENDPOINT"));
            }

            foreach (var volume in resource.Annotations.OfType<ContainerMountAnnotation>().Where(mount => mount.Type == ContainerMountType.Volume).ToList())
            {
                resource.Annotations.Remove(volume);
            }
        }

        // A key-shaped value Azure does not accept: the integration tests never call the model. The endpoint is the fixture's
        // embeddings stand-in, given below, which answers a chat request with the FakeChatClient a test gave it, else a 404.
        builder.Configuration["Parameters:azure-openai-api-key"] = "not-a-real-key";
        // Embeddings use the chat model's azure-openai-api-key, given its value above, and the endpoint the chat model shares:
        // the fixture's stand-in, which ends in /v1 and is used as is. It answers embeddings, and a chat request with the
        // FakeChatClient a test gave it, else a 404.
        builder.Configuration["Parameters:azure-openai-endpoint"] = embeddings.Endpoint;

        // Without TLS, which Mailpit does not offer: the sender is told it may send unencrypted, as it is for the AppHost's.
        builder.AddContainer(AuthenticatingSmtp, "axllent/mailpit", "v1.33")
            .WithEnvironment("MP_SMTP_AUTH", $"{SmtpUserName}:{SmtpPassword}")
            .WithEnvironment("MP_SMTP_AUTH_ALLOW_INSECURE", "true")
            .WithHttpEndpoint(targetPort: 8025)
            .WithEndpoint(targetPort: 1025, name: "smtp")
            .WithHttpHealthCheck("/livez");

        try
        {
            app = await builder.BuildAsync(timeout.Token);
            await app.StartAsync(timeout.Token);
            await app.ResourceNotifications.WaitForResourceHealthyAsync("host", timeout.Token);
            await app.ResourceNotifications.WaitForResourceHealthyAsync(AuthenticatingSmtp, timeout.Token);
        }
        catch (OperationCanceledException stalled) when (timeout.IsCancellationRequested)
        {
            throw Stalled(StillWaitingFor(app, builder.Resources), stalled);
        }

        Console.WriteLine($"The application started in {startup.Elapsed.TotalSeconds:F0} s (limit {StartupTimeout.TotalSeconds:F0} s).");
    }

    public HttpClient CreateHostClient() => App.CreateHttpClient("host");

    /// <summary>A client calling the host as a realm user; local users' passwords equal their names.</summary>
    public async Task<HttpClient> CreateHostClientAsync(string user)
    {
        using var identity = new HttpClient { BaseAddress = App.GetEndpoint("keycloak", "http") };
        Dictionary<string, string> fields = new()
        {
            ["grant_type"] = "password",
            ["client_id"] = "fabric-pilot-web",
            ["username"] = user,
            ["password"] = user,
        };
        using var form = new FormUrlEncodedContent(fields);
        using var response = await identity.PostAsync(
            new Uri(
                "/realms/fabric-pilot/protocol/openid-connect/token",
                UriKind.Relative),
            form);
        response.EnsureSuccessStatusCode();
        var token = await response.Content.ReadFromJsonAsync<TokenResponse>()
            ?? throw new InvalidOperationException("The realm returned no token.");

        var client = CreateHostClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.AccessToken);
        return client;
    }

    public async ValueTask DisposeAsync()
    {
        if (app is not null)
        {
            await app.DisposeAsync();
        }

        await embeddings.DisposeAsync();
    }

    /// <summary>
    /// A start-up that ran out of time names what it was waiting for, so its log shows the cause without a re-run (fabric
    /// #888).
    /// </summary>
    private static TimeoutException Stalled(
        string waitingFor,
        OperationCanceledException stalled) =>
        new($"The application did not start within {StartupTimeout.TotalSeconds:F0} s. {waitingFor}", stalled);

    /// <summary>
    /// Every resource that is neither running and healthy nor finished cleanly, parameters aside, with its state and
    /// health: what the start-up was still waiting for when it ran out of time.
    /// </summary>
    private static string StillWaitingFor(
        DistributedApplication? started,
        IEnumerable<IResource> resources)
    {
        if (started is null) return "It was still building the application.";

        // A parameter is a value, not something that starts.
        var waiting = resources
            .Where(resource => resource is not ParameterResource)
            .Select(resource => started.ResourceNotifications.TryGetCurrentState(resource.Name, out var current)
                ? (resource.Name, State: current.Snapshot.State?.Text, Health: current.Snapshot.HealthStatus, current.Snapshot.ExitCode)
                : (resource.Name, State: null, Health: null, ExitCode: null))
            .Where(resource => !(resource.State == KnownResourceStates.Running && resource.Health is null or HealthStatus.Healthy)
                && !(resource.State is not null && KnownResourceStates.TerminalStates.Contains(resource.State) && resource.ExitCode == 0))
            .Select(resource => $"{resource.Name} ({resource.State ?? "not created"}, health {resource.Health?.ToString() ?? "unknown"})")
            .ToList();
        return waiting.Count == 0
            ? "Every resource was running."
            : $"Still waiting for: {string.Join(", ", waiting)}.";
    }

    private sealed record TokenResponse([property: JsonPropertyName("access_token")] string AccessToken);
}
