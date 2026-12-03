using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Bajaj.Corporate.Events.Domain;

public class EventSession
{
    public int EventSessionId { get; set; }
    public int EventId { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    [MaxLength(150)]
    public string? SpeakerName { get; set; }

    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }

    [MaxLength(100)]
    public string? RoomOrTrack { get; set; }

    [JsonIgnore]
    public CorporateEvent? Event { get; set; }
}
