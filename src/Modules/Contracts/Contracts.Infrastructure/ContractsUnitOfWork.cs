using FabricPilot.BuildingBlocks.Messaging;
using FabricPilot.Modules.Contracts.Application;
using FabricPilot.Modules.Contracts.Infrastructure.Persistence;
using Wolverine.EntityFrameworkCore;

namespace FabricPilot.Modules.Contracts.Infrastructure;

public sealed class ContractsUnitOfWork(
    IDbContextOutbox<ContractsDbContext> outbox,
    IntegrationEventMetadata metadata)
    : ModuleUnitOfWork<ContractsDbContext>(
        outbox,
        metadata),
    IContractsUnitOfWork;
