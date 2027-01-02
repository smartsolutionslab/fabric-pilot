using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FabricPilot.Modules.Notifications.Infrastructure;

public static partial class NotificationsInfrastructureModule
{
    static partial void AddOwnServices(
        IServiceCollection services,
        IConfiguration configuration) => services.AddNotificationsServices(configuration);
}
