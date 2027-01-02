using FabricPilot.BuildingBlocks.Modules;
using FabricPilot.Modules.Contracts.Application;
using FabricPilot.Modules.Contracts.Infrastructure;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FabricPilot.Modules.Contracts.Api;

public sealed class ContractsModule : IModule
{
    /// <summary>The module's layers in the container, each its conventions and then its own services (ADR-0023).</summary>
    public void AddServices(
        IServiceCollection services,
        IConfiguration configuration) =>
        services
            .AddContractsApplication()
            .AddContractsInfrastructure(configuration)
            .AddContractsApi();

    public void MapEndpoints(IEndpointRouteBuilder endpoints) =>
        endpoints.MapGroup("/contracts").MapModuleEndpoints<ContractsModule>();
}
