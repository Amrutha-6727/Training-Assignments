using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Bajaj.Corporate.Events.Domain;

public class Department
{
    public int DepartmentId { get; set; }
    public int OrganizationId { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? Code { get; set; }

    [JsonIgnore]
    public Organization? Organization { get; set; }

    [JsonIgnore]
    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
