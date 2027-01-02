using FabricPilot.BuildingBlocks.Messaging;
using FabricPilot.Modules.Tickets.Application;
using FabricPilot.Modules.Tickets.Infrastructure.Persistence;
using Wolverine.EntityFrameworkCore;

namespace FabricPilot.Modules.Tickets.Infrastructure;

public sealed class TicketsUnitOfWork(
    IDbContextOutbox<TicketsDbContext> outbox,
    IntegrationEventMetadata metadata)
    : ModuleUnitOfWork<TicketsDbContext>(
        outbox,
        metadata),
    ITicketsUnitOfWork;
