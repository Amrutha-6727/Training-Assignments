using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Bajaj.Corporate.Events.Domain;

public class Organization
{
    public int OrganizationId { get; set; }

    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? Domain { get; set; }

    [MaxLength(255)]
    public string? LogoUrl { get; set; }

    public DateTime CreatedAt { get; set; }

    [JsonIgnore]
    public ICollection<Department> Departments { get; set; } = new List<Department>();

    [JsonIgnore]
    public ICollection<Employee> Employees { get; set; } = new List<Employee>();

    [JsonIgnore]
    public ICollection<EventCategory> EventCategories { get; set; } = new List<EventCategory>();

    [JsonIgnore]
    public ICollection<Venue> Venues { get; set; } = new List<Venue>();

    [JsonIgnore]
    public ICollection<CorporateEvent> Events { get; set; } = new List<CorporateEvent>();
}
