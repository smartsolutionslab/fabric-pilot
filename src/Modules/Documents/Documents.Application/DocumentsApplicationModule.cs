using Microsoft.Extensions.DependencyInjection;

namespace FabricPilot.Modules.Documents.Application;

/// <summary>
/// The module's Application layer in the container: the conventions that read its assembly, then the module's own
/// services, which <c>AddOwnServices</c> registers in DocumentsApplicationModule.Services.cs, a file the
/// project owns. Without that file the compiler drops the call (ADR-0023).
/// </summary>
public static partial class DocumentsApplicationModule
{
    private static readonly Type Layer = typeof(DocumentsApplicationModule);

    extension(IServiceCollection services)
    {
        public IServiceCollection AddDocumentsApplication()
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
