using Microsoft.Extensions.DependencyInjection;

namespace FabricPilot.Modules.Billing.Api;

/// <summary>
/// The module's Api layer in the container: the conventions that read its assembly, then the module's own
/// services, which <c>AddOwnServices</c> registers in BillingApiModule.Services.cs, a file the
/// project owns. Without that file the compiler drops the call (ADR-0023).
/// </summary>
public static partial class BillingApiModule
{
    private static readonly Type Layer = typeof(BillingApiModule);

    extension(IServiceCollection services)
    {
        public IServiceCollection AddBillingApi()
        {
            services
                .AddModulePolicies(Layer);
            AddOwnServices(services);
            return services;
        }
    }

    static partial void AddOwnServices(IServiceCollection services);
}
