using Microsoft.Extensions.Configuration;

namespace Microsoft.Extensions.DependencyInjection;

public static class NotificationsServices
{
    /// <summary>E-mail through the SMTP server of the connection string <c>mail</c>.</summary>
    public static IServiceCollection AddNotificationsServices(this IServiceCollection services, IConfiguration configuration)
    {
        Ensure.That(configuration).IsNotNull();

        return services.AddEmail(configuration);
    }
}
