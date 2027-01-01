using Microsoft.Extensions.DependencyInjection;

namespace FabricPilot.Modules.Billing.Application;

/// <summary>
/// The module's Application layer in the container: the conventions that read its assembly, then the module's own
/// services, which <c>AddOwnServices</c> registers in BillingApplicationModule.Services.cs, a file the
/// project owns. Without that file the compiler drops the call (ADR-0023).
/// </summary>
public static partial class BillingApplicationModule
{
    private static readonly Type Layer = typeof(BillingApplicationModule);

    extension(IServiceCollection services)
    {
        public IServiceCollection AddBillingApplication()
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
