using Microsoft.Extensions.DependencyInjection;

namespace FabricPilot.Modules.Knowledge.Application;

/// <summary>
/// The module's Application layer in the container: the conventions that read its assembly, then the module's own
/// services, which <c>AddOwnServices</c> registers in KnowledgeApplicationModule.Services.cs, a file the
/// project owns. Without that file the compiler drops the call (ADR-0023).
/// </summary>
public static partial class KnowledgeApplicationModule
{
    private static readonly Type Layer = typeof(KnowledgeApplicationModule);

    extension(IServiceCollection services)
    {
        public IServiceCollection AddKnowledgeApplication()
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
