using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;

namespace AzureCrate.Services;

public class ContainerService : IContainerService
{
    private readonly BlobServiceClient _blobServiceClient;

    public ContainerService(BlobServiceClient blobServiceClient)
    { _blobServiceClient = blobServiceClient; }

    public async Task<List<string>> GetAllContainersAndBlobs()
    {
        List<string> containerandBlobNames = new();

        containerandBlobNames.Add("Account Name: " + _blobServiceClient.AccountName);
        containerandBlobNames.Add("--------------------------------------------------------------------------------------------------------");
        await foreach (BlobContainerItem blobContainerItem in _blobServiceClient.GetBlobContainersAsync())
        {
            containerandBlobNames.Add("--" + blobContainerItem.Name);
            BlobContainerClient blobContainer = _blobServiceClient.GetBlobContainerClient(blobContainerItem.Name);

            await foreach (BlobItem blobItem in blobContainer.GetBlobsAsync())
            {
                var blobClient = blobContainer.GetBlobClient(blobItem.Name);
                BlobProperties properties = await blobClient.GetPropertiesAsync();
                string blobToAdd = blobItem.Name;
                if (properties.Metadata.ContainsKey("title"))
                    blobToAdd += "(" + properties.Metadata["title"] + ")";

                containerandBlobNames.Add("------" + blobToAdd);
            }
            containerandBlobNames.Add("--------------------------------------------------------------------------------------------------------");
        }
        return containerandBlobNames;
    }

    public async Task<List<string>> GetAllContainers()
    {
        List<string> containers = new();
        await foreach (BlobContainerItem blobContainerItem in _blobServiceClient.GetBlobContainersAsync())
            containers.Add(blobContainerItem.Name);

        return containers;
    }

    public async Task CreateContainer(string containerName)
    {
        BlobContainerClient blobContainerClient = _blobServiceClient.GetBlobContainerClient(containerName);
        await blobContainerClient.CreateIfNotExistsAsync(PublicAccessType.BlobContainer);
    }

    public async Task DeleteContainer(string containerName)
    {
        BlobContainerClient blobContainerClient = _blobServiceClient.GetBlobContainerClient(containerName);
        await blobContainerClient.DeleteIfExistsAsync();
    }
}