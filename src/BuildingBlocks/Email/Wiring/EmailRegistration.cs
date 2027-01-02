using FabricPilot.BuildingBlocks.Email;
using Microsoft.Extensions.Configuration;

namespace Microsoft.Extensions.DependencyInjection;

public static class EmailRegistration
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// E-mail through the SMTP server of the connection string <c>mail</c>. The settings are read when the sender is
        /// first built, which in Development is at the first e-mail. A sender address that is configured is checked when
        /// the host starts in every environment, since one without a domain would fail every e-mail.
        /// </summary>
        public IServiceCollection AddEmail(IConfiguration configuration)
        {
            Ensure.That(configuration).IsNotNull();

            services.AddOptions<SenderAddressSettings>()
                .Bind(configuration.GetSection("Notifications"))
                .Validate(
                    settings => settings.SenderAddress is not { } address || SmtpSettings.IsUsableSenderAddress(address),
                    SmtpSettings.UnusableSenderAddress)
                .ValidateOnStart();
            return services
                .AddSingleton(_ => SmtpSettings.From(configuration))
                .AddSingleton<IEmailSender, MailKitEmailSender>();
        }
    }
}
