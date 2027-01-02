using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace FabricPilot.Modules.Notifications.Tests.Email;

/// <summary>
/// A host given a sender address MailKit cannot send from does not start, naming the setting, rather than failing at
/// every e-mail. Registering e-mail asks for no settings: without them only what builds the sender fails.
/// </summary>
public class EmailStartupTests
{
    [Theory]
    [InlineData("noreply")]
    [InlineData("Kundenportal <noreply>")]
    [InlineData("")]
    [InlineData("noreply@@example.com")]
    public async Task A_host_whose_sender_address_cannot_send_does_not_start_and_names_the_setting(string address)
    {
        using var host = MailingHost(address);

        var starting = host.StartAsync(TestContext.Current.CancellationToken);

        var refused = await Should.ThrowAsync<OptionsValidationException>(() => starting);

        refused.Message.ShouldContain("Notifications:SenderAddress");
        refused.Message.ShouldContain("domain");
    }

    [Fact]
    public async Task A_host_with_a_full_sender_address_starts()
    {
        using var host = MailingHost("noreply@example.com");

        await host.StartAsync(TestContext.Current.CancellationToken);

        await host.StopAsync(TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task A_host_without_any_email_settings_starts_when_nothing_builds_the_sender()
    {
        using var host = MailingHost(null);

        await host.StartAsync(TestContext.Current.CancellationToken);

        await host.StopAsync(TestContext.Current.CancellationToken);
    }

    private static IHost MailingHost(string? senderAddress)
    {
        var builder = Host.CreateEmptyApplicationBuilder(new HostApplicationBuilderSettings());
        builder.Configuration["Notifications:SenderAddress"] = senderAddress;
        builder.Services.AddEmail(builder.Configuration);
        return builder.Build();
    }
}
