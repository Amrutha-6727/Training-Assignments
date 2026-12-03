using System.ComponentModel.DataAnnotations;

namespace PO.Models;

public class Category
{
    [Key]
    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = string.Empty;

    public string? Description { get; set; }

    // Navigation property
    public ICollection<Product> Products { get; set; }
        = new List<Product>();
}