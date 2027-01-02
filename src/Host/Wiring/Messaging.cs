using FabricPilot.BuildingBlocks.Modules;
using JasperFx.CodeGeneration;
using FabricPilot.BuildingBlocks.Persistence;
using Wolverine;
using Wolverine.EntityFrameworkCore;
using Wolverine.ErrorHandling;
using Wolverine.Postgresql;
using Wolverine.RabbitMQ;

namespace Microsoft.Extensions.DependencyInjection;

public static class Messaging
{
    extension(IServiceCollection services)
    {
        /// <summary>Wolverine with a durable outbox and inbox in the project's database, the broker as transport, and every module's consumers.</summary>
        public IServiceCollection AddMessaging(
            IConfiguration configuration,
            IReadOnlyList<IModule> modules)
        {
            Ensure.That(configuration).IsNotNull();
            Ensure.That(modules).IsNotNull();

            var database = configuration.GetConnectionString("database")
                ?? throw new InvalidOperationException("Connection string 'database' is missing; Aspire provides it.");
            var broker = configuration.GetConnectionString("messaging")
                ?? throw new InvalidOperationException("Connection string 'messaging' is missing; Aspire provides it.");

            var development = string.Equals(
                configuration[HostDefaults.EnvironmentKey],
                Environments.Development,
                StringComparison.OrdinalIgnoreCase);

            services.AddWolverine(options =>
            {
                // The host's own assembly, which holds the code below. Unset, it is the first one that registered
                // Wolverine or a library of its family: BuildingBlocks, with an event store on Marten.
                options.ApplicationAssembly = typeof(Messaging).Assembly;

                // In development the handler code is generated as the host starts. Anywhere else the host runs the code
                // .github/scripts/codegen.sh wrote into Internal/Generated, which is committed, and compiles nothing
                // (see docs/adr).
                if (development)
                {
                    options.UseRuntimeCompilation();
                    options.CodeGeneration.TypeLoadMode = TypeLoadMode.Dynamic;
                }
                else
                {
                    options.CodeGeneration.TypeLoadMode = TypeLoadMode.Static;
                }

                // The host's one data source, the pool EF Core and the rest share.
                options.PersistMessagesWithPostgresql(DatabaseDataSource.For(database), "wolverine");
                options.UseEntityFrameworkCoreTransactions();
                options.Policies.UseDurableOutboxOnAllSendingEndpoints();
                options.Policies.UseDurableInboxOnAllListeners();
                // An event a module of this host consumes goes to a local queue, not the broker (see docs/adr); durable, it is
                // stored with the publishing module's changes and its retries are scheduled in the inbox, so a restart keeps it.
                options.Policies.UseDurableLocalQueues();
                // A consumer that throws is tried again, the wait doubling from 1 second, before its message is dead-lettered
                // (seven attempts, about a minute; see docs/adr). The retry is scheduled in the durable inbox, so the
                // listener delivers other messages meanwhile.
                options.OnAnyException().ScheduleRetry(
                    TimeSpan.FromSeconds(1),
                    TimeSpan.FromSeconds(2),
                    TimeSpan.FromSeconds(4),
                    TimeSpan.FromSeconds(8),
                    TimeSpan.FromSeconds(16),
                    TimeSpan.FromSeconds(32));
                // A message given up on is dead-lettered in the wolverine_dead_letters table, where it is replayed from,
                // and not in a dead-letter queue of the broker's (see docs/adr).
                options.UseRabbitMq(new Uri(broker)).AutoProvision().DisableDeadLetterQueueing().UseConventionalRouting();

                options.Discovery.DisableConventionalDiscovery();
                options.Discovery.CustomizeHandlerDiscovery(query => query.Includes.WithNameSuffix("Consumer"));
                foreach (var module in modules)
                {
                    options.Discovery.IncludeAssembly(ModuleAssemblies.Of(
                        module,
                        "Application"));
                }

                // Every consumer run writes the use case's entry and Activity; requests keep the dispatcher's.
                options.LogConsumers();
                options.ResolveDispatcherFromScope()
                    .ResolveModuleServicesFromScope(modules);
            });

            return services;
        }
    }
}
