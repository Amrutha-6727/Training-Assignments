using System.ComponentModel.DataAnnotations;

namespace PO.Models;

public class Order
{
    [Key]
    public int OrderId { get; set; }

    public DateTime OrderDate { get; set; }

    public int CustomerId { get; set; }

    public Customer Customer { get; set; } = null!;

    public Invoice? Invoice { get; set; }

    public ICollection<OrderDetails> OrderDetails { get; set; }
        = new List<OrderDetails>();

    public int? ShipperId { get; set; }

    public Shipper? Shipper { get; set; }
}