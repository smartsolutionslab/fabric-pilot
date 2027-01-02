using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FabricPilot.Modules.Tickets.Infrastructure;

/// <summary>
/// The module's Infrastructure layer in the container: the conventions that read its assembly, then the module's own
/// services, which <c>AddOwnServices</c> registers in TicketsInfrastructureModule.Services.cs, a file the
/// project owns. Without that file the compiler drops the call (ADR-0023).
/// </summary>
public static partial class TicketsInfrastructureModule
{
    private static readonly Type Layer = typeof(TicketsInfrastructureModule);

    extension(IServiceCollection services)
    {
        public IServiceCollection AddTicketsInfrastructure(IConfiguration configuration)
        {
            services
                .AddModuleDbContextOf(Layer, configuration)
                .AddModuleUnitOfWork(Layer)
                .AddModuleAdapters(Layer);
            AddOwnServices(services, configuration);
            return services;
        }
    }

    static partial void AddOwnServices(
        IServiceCollection services,
        IConfiguration configuration);
}
