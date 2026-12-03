using System.ComponentModel.DataAnnotations;

namespace PO.Models;

public class Shipper
{
    [Key]
    public int ShipperId { get; set; }

    [Required]
    public string CompanyName { get; set; } = string.Empty;

    public string? Phone { get; set; }
    public ICollection<Order> Orders { get; set; }
    = new List<Order>();
}