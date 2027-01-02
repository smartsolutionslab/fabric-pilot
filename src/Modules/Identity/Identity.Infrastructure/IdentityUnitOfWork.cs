using FabricPilot.BuildingBlocks.Messaging;
using FabricPilot.Modules.Identity.Application;
using FabricPilot.Modules.Identity.Infrastructure.Persistence;
using Wolverine.EntityFrameworkCore;

namespace FabricPilot.Modules.Identity.Infrastructure;

public sealed class IdentityUnitOfWork(
    IDbContextOutbox<IdentityDbContext> outbox,
    IntegrationEventMetadata metadata)
    : ModuleUnitOfWork<IdentityDbContext>(
        outbox,
        metadata),
    IIdentityUnitOfWork;
