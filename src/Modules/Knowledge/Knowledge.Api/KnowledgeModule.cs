using FabricPilot.BuildingBlocks.Modules;
using FabricPilot.Modules.Knowledge.Application;
using FabricPilot.Modules.Knowledge.Infrastructure;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FabricPilot.Modules.Knowledge.Api;

public sealed class KnowledgeModule : IModule
{
    /// <summary>The module's layers in the container, each its conventions and then its own services (ADR-0023).</summary>
    public void AddServices(
        IServiceCollection services,
        IConfiguration configuration) =>
        services
            .AddKnowledgeApplication()
            .AddKnowledgeInfrastructure(configuration)
            .AddKnowledgeApi();

    public void MapEndpoints(IEndpointRouteBuilder endpoints) =>
        endpoints.MapGroup("/knowledge").MapModuleEndpoints<KnowledgeModule>();
}
