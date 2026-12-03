using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Bajaj.Corporate.Events.Domain;

public class EventCategory
{
    public int EventCategoryId { get; set; }
    public int OrganizationId { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    [MaxLength(7)]
    [RegularExpression("^#([0-9A-Fa-f]{6})$")]
    public string? ColorCode { get; set; }

    [MaxLength(50)]
    public string? Icon { get; set; }

    [JsonIgnore]
    public Organization? Organization { get; set; }

    [JsonIgnore]
    public ICollection<CorporateEvent> Events { get; set; } = new List<CorporateEvent>();
}
