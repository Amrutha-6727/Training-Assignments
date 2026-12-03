using System.ComponentModel.DataAnnotations;

namespace PO.Models;

public class Product
{
    [Key]
    public int ProductId { get; set; }

    [Display(Name = "Product Name")]
    [Required(ErrorMessage = "Product Name is required field!")]
    [MaxLength(100, ErrorMessage = "Product name can not exceed 100 characters!")]
    public string ProductName { get; set; } = string.Empty;

    [Display(Name = "Unit Price")]
    [Required(ErrorMessage = "Product Unit Price is required field!")]
    public decimal UnitPrice { get; set; }

    [Display(Name = "Product Description")]
    [Required(ErrorMessage = "Product Description is required field!")]
    [MaxLength(500, ErrorMessage = "Product description can not exceed 500 characters!")]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "Made In")]
    [MaxLength(100, ErrorMessage = "Made In value can not exceed 100 characters!")]
    [Required(ErrorMessage = "Made In is required field!")]
    public string MadeIn { get; set; } = string.Empty;

    [MaxLength(15, ErrorMessage = "Gender can not exceed 15 characters!")]
    [Required(ErrorMessage = "Gender is required field!")]
    public string? Gender { get; set; }

    public int CategoryId { get; set; }

    public Category Category { get; set; } = null!;

    public ICollection<OrderDetails> OrderDetails { get; set; }
        = new List<OrderDetails>();
    public int SupplierId { get; set; }

    public Supplier Supplier { get; set; } = null!;
}