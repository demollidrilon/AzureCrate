using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using AzureCrate.Models;
using AzureCrate.Services;

namespace AzureCrate.Controllers;

public class HomeController : Controller
{
    private readonly IContainerService _containerService;
    private readonly IBlobService _blobService;

    public HomeController(IContainerService containerService, IBlobService blobService)
    {
        _containerService = containerService;
        _blobService = blobService;
    }

    public async Task<IActionResult> Index()
    {
        var lines = await _containerService.GetAllContainersAndBlobs();

        var vm = new HomeViewModel();
        string? currentContainer = null;
        ContainerNode? currentNode = null;

        foreach (var raw in lines)
        {
            if (string.IsNullOrWhiteSpace(raw)) continue;

            if (raw.StartsWith("Account Name:", StringComparison.OrdinalIgnoreCase))
            {
                vm.AccountName = raw.Split(':', 2)[1].Trim();
                continue;
            }

            if (raw.All(c => c == '-')) continue;

            if (raw.StartsWith("--") && !raw.StartsWith("------"))
            {
                currentContainer = raw.TrimStart('-').Trim();
                currentNode = new ContainerNode { Name = currentContainer };
                vm.Containers.Add(currentNode);
                continue;
            }

            if (raw.StartsWith("------") && currentNode is not null && currentContainer is not null)
            {
                var text = raw.TrimStart('-').Trim();

                string? title = null;
                var idx = text.LastIndexOf('(');
                if (idx > 0 && text.EndsWith(")"))
                {
                    title = text.Substring(idx).Trim('(', ')');
                    text = text.Substring(0, idx).Trim();
                }

                var viewUrl = Url.Action("ViewFile", "Blob", new { name = text, containerName = currentContainer })!;

                currentNode.Blobs.Add(new BlobNode
                {
                    Name = text,
                    Title = string.IsNullOrWhiteSpace(title) ? null : title,
                    PreviewUrl = viewUrl
                });
            }
        }

        return View(vm);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    { return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier }); }
}
