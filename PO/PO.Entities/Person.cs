using System.ComponentModel.DataAnnotations;

namespace PO.Entities;

public abstract class Person:BaseEntity
{
    [Required(ErrorMessage ="ContactName is required field!")]
    [MaxLength(100,ErrorMessage ="ContactName cannot exceed 100 characters!")]
    public string ContactName { get; set; } = string.Empty;
    [Required(ErrorMessage = "Address is required field!")]
    [MaxLength(300, ErrorMessage = "address cannot exceed 300 characters!")]
    public string Address { get; set; } = string.Empty;
    [Required(ErrorMessage = "city is required ield!")]
    [MaxLength(100, ErrorMessage = "city cannot exceed 100 characters!")]
    public string City { get; set; } = string.Empty;
}
