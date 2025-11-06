using AzureCrate.Models;

namespace AzureCrate.Services;

public interface IBlobService
{
    Task<string> GetBlob(string blobName, string containerName);
    Task<List<string>> GetAllBlobs(string containerName);
    Task<List<Blob>> GetAllBlobsWithUri(string containerName);
    Task<bool> UploadBlob(string blobName, IFormFile blobFile, string containerName, Blob blob);
    Task<bool> DeleteBlob(string blobName, string containerName);
    Task<HomeViewModel> GetHierarchyAsync(CancellationToken ct = default);
}