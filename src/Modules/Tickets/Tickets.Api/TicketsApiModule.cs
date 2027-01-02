using Microsoft.Extensions.DependencyInjection;

namespace FabricPilot.Modules.Tickets.Api;

/// <summary>
/// The module's Api layer in the container: the conventions that read its assembly, then the module's own
/// services, which <c>AddOwnServices</c> registers in TicketsApiModule.Services.cs, a file the
/// project owns. Without that file the compiler drops the call (ADR-0023).
/// </summary>
public static partial class TicketsApiModule
{
    private static readonly Type Layer = typeof(TicketsApiModule);

    extension(IServiceCollection services)
    {
        public IServiceCollection AddTicketsApi()
        {
            services
                .AddModulePolicies(Layer);
            AddOwnServices(services);
            return services;
        }
    }

    static partial void AddOwnServices(IServiceCollection services);
}
