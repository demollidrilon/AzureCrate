namespace AzureCrate.Models;

public sealed class BlobNode
{
    public string Name { get; set; } = string.Empty;
    public string? Title { get; set; }
    public string? Comment { get; set; }
    public string? ContentType { get; set; }
    public long? SizeBytes { get; set; }
    public DateTimeOffset? LastModified { get; set; }
    public string PreviewUrl { get; set; } = string.Empty;
    public bool IsImage =>
        Name.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ||
        Name.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
        Name.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase) ||
        Name.EndsWith(".gif", StringComparison.OrdinalIgnoreCase) ||
        Name.EndsWith(".webp", StringComparison.OrdinalIgnoreCase) ||
        Name.EndsWith(".bmp", StringComparison.OrdinalIgnoreCase) ||
        Name.EndsWith(".svg", StringComparison.OrdinalIgnoreCase);
}

public sealed class ContainerNode
{
    public string Name { get; set; } = string.Empty;
    public List<BlobNode> Blobs { get; set; } = new();
}

public sealed class HomeViewModel
{
    public string AccountName { get; set; } = string.Empty;
    public List<ContainerNode> Containers { get; set; } = new();
}