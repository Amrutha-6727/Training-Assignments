using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PO.Entities;

public class Customer:Person
{
    [Key]
    public int CustomerId { get; set; }
   // [NotMapped]-field that is not converted into column of table
    public DateTime JoiningDate { get; set; }
    public bool IsActive { get; set; }
    public ICollection<Order>? Orders { get; set; }

}
