using FabricPilot.BuildingBlocks.Messaging;
using FabricPilot.Modules.Notifications.Application;
using FabricPilot.Modules.Notifications.Infrastructure.Persistence;
using Wolverine.EntityFrameworkCore;

namespace FabricPilot.Modules.Notifications.Infrastructure;

public sealed class NotificationsUnitOfWork(
    IDbContextOutbox<NotificationsDbContext> outbox,
    IntegrationEventMetadata metadata)
    : ModuleUnitOfWork<NotificationsDbContext>(
        outbox,
        metadata),
    INotificationsUnitOfWork;
