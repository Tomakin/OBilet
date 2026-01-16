using System.Text;
using System.Text.Json;
using OBilet.Models.Obilet;
using OBilet.Models.Options;
using Microsoft.Extensions.Options;

namespace OBilet.Services;

public sealed class ObiletClient
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = null,
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _httpClient;
    private readonly ObiletOptions _options;

    public ObiletClient(HttpClient httpClient, IOptions<ObiletOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
    }

    public async Task<ApiResponse<SessionDataDto>?> GetSessionAsync()
    {
        var payload = new GetSessionRequest
        {
            Type = _options.DeviceType,
            Connection = new ObiletConnectionInfo
            {
                IpAddress = _options.ConnectionIp,
                Port = _options.ConnectionPort
            },
            Browser = new BrowserInfo
            {
                Name = _options.BrowserName,
                Version = _options.BrowserVersion
            }
        };

        return await PostAsync<ApiResponse<SessionDataDto>>("/api/client/getsession", payload);
    }

    public async Task<ApiResponse<List<LocationDto>>?> GetBusLocationsAsync(DeviceSessionDto deviceSession, string? keyword)
    {
        var payload = new GetBusLocationsRequest
        {
            Data = string.IsNullOrWhiteSpace(keyword) ? null : keyword,
            DeviceSession = deviceSession,
            Date = DateTime.Now.ToString("O"),
            Language = _options.Language
        };

        return await PostAsync<ApiResponse<List<LocationDto>>>("/api/location/getbuslocations", payload);
    }

    public async Task<ApiResponse<List<JourneyListItemDto>>?> GetJourneysAsync(
        DeviceSessionDto deviceSession,
        int originId,
        int destinationId,
        DateOnly departureDate)
    {
        var payload = new GetBusJourneysRequest
        {
            DeviceSession = deviceSession,
            Date = DateTime.Now.ToString("O"),
            Language = _options.Language,
            Data = new JourneySearchData
            {
                OriginId = originId,
                DestinationId = destinationId,
                DepartureDate = departureDate.ToString("yyyy-MM-dd")
            }
        };

        return await PostAsync<ApiResponse<List<JourneyListItemDto>>>("/api/journey/getbusjourneys", payload);
    }

    private async Task<T?> PostAsync<T>(string path, object payload)
    {
        var json = JsonSerializer.Serialize(payload, SerializerOptions);
        using var content = new StringContent(json, Encoding.UTF8, "application/json");
        using var response = await _httpClient.PostAsync(path, content);
        response.EnsureSuccessStatusCode();
        await using var stream = await response.Content.ReadAsStreamAsync();
        return await JsonSerializer.DeserializeAsync<T>(stream, SerializerOptions);
    }
}
