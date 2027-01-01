using FabricPilot.BuildingBlocks.Blobs;
using FabricPilot.BuildingBlocks.Persistence;
using FabricPilot.Modules.Tickets.Domain.Tickets;
using FabricPilot.Modules.Tickets.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FabricPilot.Modules.Tickets.Infrastructure.Storage;

/// <summary>
/// Moves the attachments stored before their names carried the tenant, <c>{ticket}/{attachment}</c>, under the tenant
/// of the ticket that names them, where <see cref="AzureBlobStore"/> reads them. A blob no ticket names stays where it
/// is: nothing serves it, under either name.
/// </summary>
public sealed class LegacyAttachmentNames(
    TicketsDbContext tickets,
    IConfiguration configuration) : IDataMigration
{
    public async Task RunAsync(CancellationToken cancellationToken)
    {
        var blobs = configuration.StoredBlobsOf(AttachmentStorage.Container);
        List<(string Name, TicketId Ticket)> legacy = [];
        foreach (var name in await blobs.NamesAsync(cancellationToken))
        {
            if (name.Split('/') is [var ticket, var attachment] && Guid.TryParse(
                ticket,
                out var ticketId) && Guid.TryParse(attachment, out _))
            {
                legacy.Add((name, new TicketId(ticketId)));
            }
        }

        if (legacy.Count == 0) return;

        var tenants = await TenantsOfAsync([.. legacy.Select(blob => blob.Ticket).Distinct()], cancellationToken);
        foreach (var (name, ticket) in legacy.Where(blob => tenants.ContainsKey(blob.Ticket)))
        {
            await blobs.MoveAsync(name, AzureBlobStore.TenantName(tenants[ticket], name), cancellationToken);
        }
    }

    /// <summary>
    /// The tenant of each ticket, read across every tenant's rows: the runner works for no tenant, and only reads them.
    /// </summary>
    private async Task<Dictionary<TicketId, string>> TenantsOfAsync(
        List<TicketId> ids,
        CancellationToken cancellationToken)
    {
        var rows = await tickets.Set<Ticket>()
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(ticket => ids.Contains(ticket.Id))
            .Select(ticket => new { ticket.Id, Tenant = EF.Property<string>(ticket, "TenantId") })
            .ToListAsync(cancellationToken);
        return rows.ToDictionary(row => row.Id, row => row.Tenant);
    }
}
