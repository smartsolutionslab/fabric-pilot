using FabricPilot.BuildingBlocks.Email;
using Microsoft.Extensions.Configuration;

namespace Microsoft.Extensions.DependencyInjection;

public static class EmailRegistration
{
    extension(IServiceCollection services)
    {
        /// <summary>E-mail through the SMTP server of the connection string <c>mail</c>.</summary>
        public IServiceCollection AddEmail(IConfiguration configuration)
        {
            Ensure.That(configuration).IsNotNull();

            return services
                .AddSingleton(_ => SmtpSettings.From(configuration))
                .AddSingleton<IEmailSender, MailKitEmailSender>();
        }
    }
}
