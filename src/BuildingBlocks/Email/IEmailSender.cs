namespace FabricPilot.BuildingBlocks.Email;

/// <summary>Sends e-mail. A failure throws, so the caller's message is retried.</summary>
public interface IEmailSender
{
    Task SendAsync(
        EmailMessage message,
        CancellationToken cancellationToken);
}
