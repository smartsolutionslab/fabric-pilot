using FabricPilot.BuildingBlocks.Modules;
using FabricPilot.Modules.Documents.Application;
using FabricPilot.Modules.Documents.Infrastructure;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FabricPilot.Modules.Documents.Api;

public sealed class DocumentsModule : IModule
{
    /// <summary>The module's layers in the container, each its conventions and then its own services (ADR-0023).</summary>
    public void AddServices(
        IServiceCollection services,
        IConfiguration configuration) =>
        services
            .AddDocumentsApplication()
            .AddDocumentsInfrastructure(configuration)
            .AddDocumentsApi();

    public void MapEndpoints(IEndpointRouteBuilder endpoints) =>
        endpoints.MapGroup("/documents").MapModuleEndpoints<DocumentsModule>();
}
