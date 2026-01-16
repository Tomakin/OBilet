using System.Text.Json.Serialization;

namespace OBilet.Models.Obilet;

public sealed class GetBusLocationsRequest
{
    [JsonPropertyName("data")]
    public string? Data { get; set; }

    [JsonPropertyName("device-session")]
    public DeviceSessionDto DeviceSession { get; set; } = new();

    [JsonPropertyName("date")]
    public string Date { get; set; } = string.Empty;

    [JsonPropertyName("language")]
    public string Language { get; set; } = string.Empty;
}

public sealed class GetBusJourneysRequest
{
    [JsonPropertyName("device-session")]
    public DeviceSessionDto DeviceSession { get; set; } = new();

    [JsonPropertyName("date")]
    public string Date { get; set; } = string.Empty;

    [JsonPropertyName("language")]
    public string Language { get; set; } = string.Empty;

    [JsonPropertyName("data")]
    public JourneySearchData Data { get; set; } = new();
}

public sealed class JourneySearchData
{
    [JsonPropertyName("origin-id")]
    public int OriginId { get; set; }

    [JsonPropertyName("destination-id")]
    public int DestinationId { get; set; }

    [JsonPropertyName("departure-date")]
    public string DepartureDate { get; set; } = string.Empty;
}
