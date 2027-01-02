using FabricPilot.BuildingBlocks.Modules;
using FabricPilot.Modules.Tickets.Application;
using FabricPilot.Modules.Tickets.Infrastructure;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FabricPilot.Modules.Tickets.Api;

public sealed class TicketsModule : IModule
{
    /// <summary>The module's layers in the container, each its conventions and then its own services (ADR-0023).</summary>
    public void AddServices(
        IServiceCollection services,
        IConfiguration configuration) =>
        services
            .AddTicketsApplication()
            .AddTicketsInfrastructure(configuration)
            .AddTicketsApi();

    public void MapEndpoints(IEndpointRouteBuilder endpoints) =>
        endpoints.MapGroup("/tickets").MapModuleEndpoints<TicketsModule>();
}
