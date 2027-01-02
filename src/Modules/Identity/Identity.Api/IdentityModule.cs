using FabricPilot.BuildingBlocks.Modules;
using FabricPilot.Modules.Identity.Application;
using FabricPilot.Modules.Identity.Infrastructure;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FabricPilot.Modules.Identity.Api;

public sealed class IdentityModule : IModule
{
    /// <summary>The module's layers in the container, each its conventions and then its own services (ADR-0023).</summary>
    public void AddServices(
        IServiceCollection services,
        IConfiguration configuration) =>
        services
            .AddIdentityApplication()
            .AddIdentityInfrastructure(configuration)
            .AddIdentityApi();

    public void MapEndpoints(IEndpointRouteBuilder endpoints) =>
        endpoints.MapGroup("/identity").MapModuleEndpoints<IdentityModule>();
}
