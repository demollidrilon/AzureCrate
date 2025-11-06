using System.ComponentModel.DataAnnotations;

namespace AzureCrate.Models;

public class Container
{
    [Required]
    public string Name { get; set; } = string.Empty;
}