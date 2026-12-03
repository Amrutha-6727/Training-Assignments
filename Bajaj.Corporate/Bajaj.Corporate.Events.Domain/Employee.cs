using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Bajaj.Corporate.Events.Domain;

public class Employee
{
    public int EmployeeId { get; set; }
    public int OrganizationId { get; set; }
    public int DepartmentId { get; set; }
    public int UserId { get; set; }

    [Required, MaxLength(50)]
    public string EmployeeCode { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Designation { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    [JsonIgnore]
    public Organization? Organization { get; set; }

    [JsonIgnore]
    public Department? Department { get; set; }

    [JsonIgnore]
    public User? User { get; set; }

    [JsonIgnore]
    public ICollection<CorporateEvent> OrganizedEvents { get; set; } = new List<CorporateEvent>();

    [JsonIgnore]
    public ICollection<EventFeedback> Feedback { get; set; } = new List<EventFeedback>();
}
