using Microsoft.Extensions.DependencyInjection;

namespace FabricPilot.Modules.Tickets.Application;

/// <summary>
/// The module's Application layer in the container: the conventions that read its assembly, then the module's own
/// services, which <c>AddOwnServices</c> registers in TicketsApplicationModule.Services.cs, a file the
/// project owns. Without that file the compiler drops the call (ADR-0023).
/// </summary>
public static partial class TicketsApplicationModule
{
    private static readonly Type Layer = typeof(TicketsApplicationModule);

    extension(IServiceCollection services)
    {
        public IServiceCollection AddTicketsApplication()
        {
            services
                .AddModuleHandlers(Layer)
                .AddModuleDomainEventReactions(Layer);
            AddOwnServices(services);
            return services;
        }
    }

    static partial void AddOwnServices(IServiceCollection services);
}
