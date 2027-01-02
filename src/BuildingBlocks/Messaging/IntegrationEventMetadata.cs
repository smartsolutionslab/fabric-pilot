using FabricPilot.Contracts;
using FabricPilot.BuildingBlocks.Tenancy;

namespace FabricPilot.BuildingBlocks.Messaging;

/// <summary>
/// How a unit of work fills the metadata of an event it publishes. A service of the request's scope, which every
/// unit of work takes by constructor (ADR-0028); a project that fills its own metadata changes this one class.
/// </summary>
public sealed class IntegrationEventMetadata(
    TimeProvider time,
    ITenantContext tenants)
{
    /// <summary>
    /// The event with new metadata: a Guid v7 identifier and the current time, and the current tenant. Called once per
    /// publish, before the event is saved, so every delivery of it carries the same metadata.
    /// </summary>
    public IntegrationEvent Fill(IntegrationEvent integrationEvent)
    {
        Ensure.That(integrationEvent).IsNotNull();

        // Like a row, an event belongs to a tenant: one published without a tenant is refused, as saving one would be,
        // except where the records shared by all tenants are written, whose events concern every tenant.
        var tenantId = tenants.TenantId;
        if (tenantId is null && !tenants.WritesSharedRecords)
        {
            throw new InvalidOperationException($"{integrationEvent.GetType().Name} is published without a tenant; begin a TenantScope for work outside a request, or publish from an endpoint mapped with WritesSharedRecords().");
        }

        var metadata = new EventMetadata(
            Guid.CreateVersion7(),
            time.GetUtcNow(),
            tenantId);
        return integrationEvent with { Metadata = metadata };
    }
}
