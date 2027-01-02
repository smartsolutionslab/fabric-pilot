namespace FabricPilot.BuildingBlocks.Email;

/// <summary>A plain-text e-mail to one address; the sender is the configured address.</summary>
public sealed record EmailMessage(
    string To,
    string Subject,
    string Body);
