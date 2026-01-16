using System.Text.Json.Serialization;

namespace OBilet.Models.Obilet;

public sealed class JourneyListItemDto
{
    [JsonPropertyName("id")]
    public int? Id { get; set; }

    [JsonPropertyName("origin-location")]
    public string? OriginLocation { get; set; }

    [JsonPropertyName("destination-location")]
    public string? DestinationLocation { get; set; }

    [JsonPropertyName("journey")]
    public JourneyDto? Journey { get; set; }
}

public sealed class JourneyDto
{
    [JsonPropertyName("departure")]
    public DateTime? Departure { get; set; }

    [JsonPropertyName("arrival")]
    public DateTime? Arrival { get; set; }

    [JsonPropertyName("origin")]
    public string? Origin { get; set; }

    [JsonPropertyName("destination")]
    public string? Destination { get; set; }

    [JsonPropertyName("internet-price")]
    public decimal? InternetPrice { get; set; }

    [JsonPropertyName("currency")]
    public string? Currency { get; set; }
}
