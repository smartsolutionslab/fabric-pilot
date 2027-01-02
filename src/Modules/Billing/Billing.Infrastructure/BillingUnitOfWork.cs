using FabricPilot.BuildingBlocks.Messaging;
using FabricPilot.Modules.Billing.Application;
using FabricPilot.Modules.Billing.Infrastructure.Persistence;
using Wolverine.EntityFrameworkCore;

namespace FabricPilot.Modules.Billing.Infrastructure;

public sealed class BillingUnitOfWork(
    IDbContextOutbox<BillingDbContext> outbox,
    IntegrationEventMetadata metadata)
    : ModuleUnitOfWork<BillingDbContext>(
        outbox,
        metadata),
    IBillingUnitOfWork;
