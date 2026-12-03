using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Bajaj.Corporate.Events.Domain;

public class EventFeedback
{
    public int EventFeedbackId { get; set; }
    public int EventId { get; set; }
    public int EmployeeId { get; set; }

    [Range(1, 5)]
    public int Rating { get; set; }

    public string? Comments { get; set; }
    public DateTime SubmittedAt { get; set; }

    [JsonIgnore]
    public CorporateEvent? Event { get; set; }

    [JsonIgnore]
    public Employee? Employee { get; set; }
}
