using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Bajaj.Corporate.Events.Domain;

public class CorporateEvent
{
    public int CorporateEventId { get; set; }
    public int OrganizationId { get; set; }
    public int CategoryId { get; set; }
    public int VenueId { get; set; }
    public int OrganizerId { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    [MaxLength(255)]
    public string? BannerUrl { get; set; }

    public DateTime StartDateTime { get; set; }
    public DateTime EndDateTime { get; set; }
    public DateTime? RegistrationDeadline { get; set; }

    [Range(1, int.MaxValue)]
    public int? MaxAttendees { get; set; }

    [Required, MaxLength(20)]
    [RegularExpression("^(Draft|Published|Ongoing|Completed|Cancelled)$")]
    public string Status { get; set; } = "Draft";

    public bool IsMandatory { get; set; }

    [JsonIgnore]
    public Organization? Organization { get; set; }

    [JsonIgnore]
    public EventCategory? Category { get; set; }

    [JsonIgnore]
    public Venue? Venue { get; set; }

    [JsonIgnore]
    public Employee? Organizer { get; set; }

    [JsonIgnore]
    public ICollection<EventSession> Sessions { get; set; } = new List<EventSession>();

    [JsonIgnore]
    public ICollection<EventFeedback> Feedback { get; set; } = new List<EventFeedback>();
}
