using FabricPilot.BuildingBlocks.Messaging;
using FabricPilot.Modules.Documents.Application;
using FabricPilot.Modules.Documents.Infrastructure.Persistence;
using Wolverine.EntityFrameworkCore;

namespace FabricPilot.Modules.Documents.Infrastructure;

public sealed class DocumentsUnitOfWork(
    IDbContextOutbox<DocumentsDbContext> outbox,
    IntegrationEventMetadata metadata)
    : ModuleUnitOfWork<DocumentsDbContext>(
        outbox,
        metadata),
    IDocumentsUnitOfWork;
