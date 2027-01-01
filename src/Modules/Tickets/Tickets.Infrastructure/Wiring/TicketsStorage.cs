using FabricPilot.Modules.Tickets.Infrastructure.Storage;
using Microsoft.Extensions.Configuration;

namespace Microsoft.Extensions.DependencyInjection;

public static class TicketsStorage
{
    extension(IServiceCollection services)
    {
        /// <summary>The attachments' blob storage.</summary>
        public IServiceCollection AddTicketsStorage(IConfiguration configuration) =>
            services.AddBlobStorage(configuration, AttachmentStorage.Container);
    }
}
