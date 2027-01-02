using Microsoft.Extensions.DependencyInjection;

namespace FabricPilot.Modules.Identity.Application;

/// <summary>
/// The module's Application layer in the container: the conventions that read its assembly, then the module's own
/// services, which <c>AddOwnServices</c> registers in IdentityApplicationModule.Services.cs, a file the
/// project owns. Without that file the compiler drops the call (ADR-0023).
/// </summary>
public static partial class IdentityApplicationModule
{
    private static readonly Type Layer = typeof(IdentityApplicationModule);

    extension(IServiceCollection services)
    {
        public IServiceCollection AddIdentityApplication()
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
