using Azure.Storage.Sas;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using AzureCrate.Models;

namespace AzureCrate.Services;

public class BlobService : IBlobService
{
    private readonly BlobServiceClient _blobServiceClient;

    public BlobService(BlobServiceClient blobServiceClient)
    { _blobServiceClient = blobServiceClient; }

    public async Task<string> GetBlob(string blobName, string containerName)
    {
        BlobContainerClient blobContainerClient = _blobServiceClient.GetBlobContainerClient(containerName);
        var blobClient = blobContainerClient.GetBlobClient(blobName);

        return blobClient.Uri.AbsoluteUri;
    }

    public async Task<List<string>> GetAllBlobs(string containerName)
    {
        BlobContainerClient blobContainerClient = _blobServiceClient.GetBlobContainerClient(containerName);

        var blobs = blobContainerClient.GetBlobsAsync();
        var blobsString = new List<string>();
        await foreach (var blob in blobs)
            blobsString.Add(blob.Name);

        return blobsString;
    }

    public async Task<List<Blob>> GetAllBlobsWithUri(string containerName)
    {
        BlobContainerClient blobContainerClient = _blobServiceClient.GetBlobContainerClient(containerName);
        var blobs = blobContainerClient.GetBlobsAsync();
        var blobList = new List<Blob>();
        string sasContainerSignature = string.Empty;

        if (blobContainerClient.CanGenerateSasUri)
        {
            BlobSasBuilder sasBuilder = new BlobSasBuilder()
            {
                BlobContainerName = blobContainerClient.Name,
                Resource = "c",
                ExpiresOn = DateTimeOffset.UtcNow.AddHours(1)
            };
            sasBuilder.SetPermissions(BlobSasPermissions.Read);
            sasContainerSignature = blobContainerClient.GenerateSasUri(sasBuilder).AbsoluteUri.Split('?')[1].ToString();
        }

        await foreach (var blob in blobs)
        {
            var blobClient = blobContainerClient.GetBlobClient(blob.Name);
            Blob singleBlob = new Blob()
            {
                Uri = blobClient.Uri.AbsoluteUri + "?" + sasContainerSignature,
            };

            //if (blobClient.CanGenerateSasUri)
            //{
            //    BlobSasBuilder sasBuilder = new BlobSasBuilder()
            //    {
            //        BlobContainerName = blobClient.GetParentBlobContainerClient().Name,
            //        BlobName = blobClient.Name,
            //        Resource = "b",
            //        ExpiresOn = DateTimeOffset.UtcNow.AddHours(1)
            //    };

            //    sasBuilder.SetPermissions(BlobSasPermissions.Read);

            //    singleBlob.Uri = blobClient.GenerateSasUri(sasBuilder).AbsoluteUri;
            //}

            BlobProperties properties = await blobClient.GetPropertiesAsync();
            if (properties.Metadata.ContainsKey("title"))
                singleBlob.Title = properties.Metadata["title"];

            if (properties.Metadata.ContainsKey("comment"))
                singleBlob.Comment = properties.Metadata["comment"];

            blobList.Add(singleBlob);
        }

        return blobList;
    }

    public async Task<bool> UploadBlob(string blobName, IFormFile blobFile, string containerName, Blob blob)
    {
        BlobContainerClient blobContainerClient = _blobServiceClient.GetBlobContainerClient(containerName);
        var blobClient = blobContainerClient.GetBlobClient(blobName);
        var httpHeaders = new BlobHttpHeaders()
        {
            ContentType = blobFile.ContentType
        };

        IDictionary<string, string> metadata = new Dictionary<string, string>();
        metadata.Add("title", blob.Title);
        metadata["comment"] = blob.Comment;

        var result = await blobClient.UploadAsync(blobFile.OpenReadStream(), httpHeaders, metadata);

        if (result != null) return true;

        return false;
    }

    public async Task<bool> DeleteBlob(string blobName, string containerName)
    {
        BlobContainerClient blobContainerClient = _blobServiceClient.GetBlobContainerClient(containerName);
        var blobClient = blobContainerClient.GetBlobClient(blobName);

        return await blobClient.DeleteIfExistsAsync();
    }

    public async Task<HomeViewModel> GetHierarchyAsync(CancellationToken ct = default)
    {
        var model = new HomeViewModel { AccountName = _blobServiceClient.AccountName };

        async Task<string?> BuildContainerSignatureAsync(BlobContainerClient c)
        {
            if (c.CanGenerateSasUri)
            {
                var b = new BlobSasBuilder
                {
                    BlobContainerName = c.Name,
                    Resource = "c",
                    ExpiresOn = DateTimeOffset.UtcNow.AddHours(1)
                };
                b.SetPermissions(BlobSasPermissions.Read);
                return c.GenerateSasUri(b).Query;
            }
            return null;
        }

        await foreach (var containerItem in _blobServiceClient.GetBlobContainersAsync(cancellationToken: ct))
        {
            var containerClient = _blobServiceClient.GetBlobContainerClient(containerItem.Name);
            var containerNode = new ContainerNode { Name = containerItem.Name };
            string? containerQuery = await BuildContainerSignatureAsync(containerClient);

            await foreach (var blobItem in containerClient.GetBlobsAsync(cancellationToken: ct))
            {
                var blobClient = containerClient.GetBlobClient(blobItem.Name);

                string previewUrl;
                if (blobClient.CanGenerateSasUri)
                {
                    var bb = new BlobSasBuilder
                    {
                        BlobContainerName = containerClient.Name,
                        BlobName = blobClient.Name,
                        Resource = "b",
                        ExpiresOn = DateTimeOffset.UtcNow.AddHours(1)
                    };
                    bb.SetPermissions(BlobSasPermissions.Read);
                    previewUrl = blobClient.GenerateSasUri(bb).AbsoluteUri;
                }
                else if (!string.IsNullOrEmpty(containerQuery))
                    previewUrl = $"{blobClient.Uri.AbsoluteUri}{containerQuery}";
                else
                    previewUrl = blobClient.Uri.AbsoluteUri;

                BlobProperties props = await blobClient.GetPropertiesAsync(cancellationToken: ct);
                props.Metadata.TryGetValue("title", out var title);
                props.Metadata.TryGetValue("comment", out var comment);

                containerNode.Blobs.Add(new BlobNode
                {
                    Name = blobItem.Name,
                    Title = string.IsNullOrWhiteSpace(title) ? null : title,
                    Comment = string.IsNullOrWhiteSpace(comment) ? null : comment,
                    ContentType = props.ContentType,
                    SizeBytes = props.ContentLength,
                    LastModified = props.LastModified,
                    PreviewUrl = previewUrl
                });
            }

            model.Containers.Add(containerNode);
        }

        return model;
    }
}