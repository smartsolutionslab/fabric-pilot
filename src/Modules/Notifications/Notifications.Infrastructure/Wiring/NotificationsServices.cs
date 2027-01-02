using Microsoft.Extensions.Configuration;

namespace Microsoft.Extensions.DependencyInjection;

public static class NotificationsServices
{
    extension(IServiceCollection services)
    {
        /// <summary>E-mail through the SMTP server of the connection string <c>mail</c>.</summary>
        public IServiceCollection AddNotificationsServices(IConfiguration configuration)
        {
            Ensure.That(configuration).IsNotNull();

            return services.AddEmail(configuration);
        }
    }
}
