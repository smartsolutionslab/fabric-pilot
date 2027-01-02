using Azure.Storage.Blobs;
using FabricPilot.BuildingBlocks.Blobs;
using FabricPilot.BuildingBlocks.Tenancy;
using Microsoft.Extensions.Configuration;

namespace Microsoft.Extensions.DependencyInjection;

public static class BlobStorageRegistration
{
    private const string ConnectionName = "blobs";

    extension(IServiceCollection services)
    {
        /// <summary>
        /// The <see cref="IBlobStore"/> over one container of the blob storage whose connection Aspire provides as
        /// <c>blobs</c>. One module stores files; a second one's container is a decision (docs/adr/0057).
        /// </summary>
        public IServiceCollection AddBlobStorage(
            IConfiguration configuration,
            string container)
        {
            Ensure.That(configuration).IsNotNull();
            Ensure.That(container).IsNotNullOrWhiteSpace();

            return services
                .AddSingleton(_ => ServiceOf(configuration))
                .AddScoped<IBlobStore>(provider => new AzureBlobStore(
                    provider.GetRequiredService<BlobServiceClient>().GetBlobContainerClient(container),
                    provider.GetRequiredService<ITenantContext>()));
        }
    }

    extension(IConfiguration configuration)
    {
        /// <summary>Every blob of the container, for the MigrationRunner's steps.</summary>
        public StoredBlobs StoredBlobsOf(string container)
        {
            Ensure.That(configuration).IsNotNull();
            Ensure.That(container).IsNotNullOrWhiteSpace();

            return new StoredBlobs(ServiceOf(configuration).GetBlobContainerClient(container));
        }
    }

    private static BlobServiceClient ServiceOf(IConfiguration configuration) =>
        BlobServiceClients.Create(configuration.GetConnectionString(ConnectionName)
            ?? throw new InvalidOperationException($"Connection string '{ConnectionName}' is missing; Aspire provides it."));
}
