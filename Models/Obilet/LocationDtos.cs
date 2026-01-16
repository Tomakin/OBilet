using System.Text.Json.Serialization;

namespace OBilet.Models.Obilet;

public sealed class LocationDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("rank")]
    public int? Rank { get; set; }
}
