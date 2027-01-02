using Azure.Storage.Blobs;

namespace FabricPilot.BuildingBlocks.Blobs;

/// <summary>
/// Every blob of one container by its stored name, the tenant in front included, for a step of the MigrationRunner that
/// moves files to new names. It works for no tenant and serves no request: the host takes <see cref="IBlobStore"/>.
/// </summary>
public sealed class StoredBlobs(BlobContainerClient container)
{
    /// <summary>The names stored in the container; none when it does not exist yet.</summary>
    public async Task<IReadOnlyList<string>> NamesAsync(CancellationToken cancellationToken)
    {
        if (!await container.ExistsAsync(cancellationToken)) return [];

        List<string> names = [];
        await foreach (var blob in container.GetBlobsAsync(cancellationToken: cancellationToken))
        {
            names.Add(blob.Name);
        }

        return names;
    }

    /// <summary>Copies the blob to its new name, over what was there, then deletes it under the old one.</summary>
    public async Task MoveAsync(
        string from,
        string to,
        CancellationToken cancellationToken)
    {
        var source = container.GetBlobClient(from);
        await using (var content = await source.OpenReadAsync(cancellationToken: cancellationToken))
        {
            await container.GetBlobClient(to).UploadAsync(content, overwrite: true, cancellationToken);
        }

        await source.DeleteIfExistsAsync(cancellationToken: cancellationToken);
    }
}
