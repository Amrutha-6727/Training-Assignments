using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Bajaj.Corporate.Events.Domain;

public class Venue
{
    public int VenueId { get; set; }
    public int OrganizationId { get; set; }

    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    [RegularExpression("^(Physical|Virtual|Hybrid)$")]
    public string LocationType { get; set; } = "Physical";

    [Required, MaxLength(255)]
    public string AddressOrLink { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int? MaxCapacity { get; set; }

    [JsonIgnore]
    public Organization? Organization { get; set; }

    [JsonIgnore]
    public ICollection<CorporateEvent> Events { get; set; } = new List<CorporateEvent>();
}
