using Microsoft.Extensions.DependencyInjection;

namespace FabricPilot.Modules.Documents.Api;

/// <summary>
/// The module's Api layer in the container: the conventions that read its assembly, then the module's own
/// services, which <c>AddOwnServices</c> registers in DocumentsApiModule.Services.cs, a file the
/// project owns. Without that file the compiler drops the call (ADR-0023).
/// </summary>
public static partial class DocumentsApiModule
{
    private static readonly Type Layer = typeof(DocumentsApiModule);

    extension(IServiceCollection services)
    {
        public IServiceCollection AddDocumentsApi()
        {
            services
                .AddModulePolicies(Layer);
            AddOwnServices(services);
            return services;
        }
    }

    static partial void AddOwnServices(IServiceCollection services);
}
