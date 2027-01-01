using FabricPilot.BuildingBlocks.Modules;
using FabricPilot.Modules.Billing.Application;
using FabricPilot.Modules.Billing.Infrastructure;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FabricPilot.Modules.Billing.Api;

public sealed class BillingModule : IModule
{
    /// <summary>The module's layers in the container, each its conventions and then its own services (ADR-0023).</summary>
    public void AddServices(
        IServiceCollection services,
        IConfiguration configuration) =>
        services
            .AddBillingApplication()
            .AddBillingInfrastructure(configuration)
            .AddBillingApi();

    public void MapEndpoints(IEndpointRouteBuilder endpoints) =>
        endpoints.MapGroup("/billing").MapModuleEndpoints<BillingModule>();
}
