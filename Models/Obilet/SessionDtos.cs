using System.Text.Json.Serialization;

namespace OBilet.Models.Obilet;

public sealed class SessionDataDto
{
    [JsonPropertyName("session-id")]
    public string? SessionId { get; set; }

    [JsonPropertyName("device-id")]
    public string? DeviceId { get; set; }
}

public sealed class DeviceSessionDto
{
    [JsonPropertyName("session-id")]
    public string SessionId { get; set; } = string.Empty;

    [JsonPropertyName("device-id")]
    public string DeviceId { get; set; } = string.Empty;
}

public sealed class GetSessionRequest
{
    [JsonPropertyName("type")]
    public int Type { get; set; }

    [JsonPropertyName("connection")]
    public ObiletConnectionInfo Connection { get; set; } = new();

    [JsonPropertyName("browser")]
    public BrowserInfo Browser { get; set; } = new();
}

public sealed class ObiletConnectionInfo
{
    [JsonPropertyName("ip-address")]
    public string IpAddress { get; set; } = string.Empty;

    [JsonPropertyName("port")]
    public string Port { get; set; } = string.Empty;
}

public sealed class BrowserInfo
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("version")]
    public string Version { get; set; } = string.Empty;
}
