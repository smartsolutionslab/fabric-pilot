using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FabricPilot.Modules.Tickets.Infrastructure;

public static partial class TicketsInfrastructureModule
{
    static partial void AddOwnServices(
        IServiceCollection services,
        IConfiguration configuration) => services.AddTicketsStorage(configuration);
}
