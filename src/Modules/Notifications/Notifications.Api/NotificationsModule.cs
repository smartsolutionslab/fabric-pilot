using FabricPilot.BuildingBlocks.Modules;
using FabricPilot.Modules.Notifications.Application;
using FabricPilot.Modules.Notifications.Infrastructure;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FabricPilot.Modules.Notifications.Api;

public sealed class NotificationsModule : IModule
{
    /// <summary>The module's layers in the container, each its conventions and then its own services (ADR-0023).</summary>
    public void AddServices(
        IServiceCollection services,
        IConfiguration configuration) =>
        services
            .AddNotificationsApplication()
            .AddNotificationsInfrastructure(configuration)
            .AddNotificationsApi();

    public void MapEndpoints(IEndpointRouteBuilder endpoints) =>
        endpoints.MapGroup("/notifications").MapModuleEndpoints<NotificationsModule>();
}
