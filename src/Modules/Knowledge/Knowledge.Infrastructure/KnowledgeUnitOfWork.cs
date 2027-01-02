using FabricPilot.BuildingBlocks.Messaging;
using FabricPilot.Modules.Knowledge.Application;
using FabricPilot.Modules.Knowledge.Infrastructure.Persistence;
using Wolverine.EntityFrameworkCore;

namespace FabricPilot.Modules.Knowledge.Infrastructure;

public sealed class KnowledgeUnitOfWork(
    IDbContextOutbox<KnowledgeDbContext> outbox,
    IntegrationEventMetadata metadata)
    : ModuleUnitOfWork<KnowledgeDbContext>(
        outbox,
        metadata),
    IKnowledgeUnitOfWork;
