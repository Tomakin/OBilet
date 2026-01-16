using OBilet.Models.Obilet;

namespace OBilet.Services;

public sealed class ObiletSessionProvider
{
    public const string SessionIdKey = "obilet_session_id";
    public const string DeviceIdKey = "obilet_device_id";

    private readonly ObiletClient _client;

    public ObiletSessionProvider(ObiletClient client)
    {
        _client = client;
    }

    public async Task<DeviceSessionDto> GetOrCreateAsync(HttpContext httpContext)
    {
        var session = httpContext.Session;
        var sessionId = session.GetString(SessionIdKey);
        var deviceId = session.GetString(DeviceIdKey);

        if (!string.IsNullOrWhiteSpace(sessionId) && !string.IsNullOrWhiteSpace(deviceId))
        {
            return new DeviceSessionDto
            {
                SessionId = sessionId,
                DeviceId = deviceId
            };
        }

        var response = await _client.GetSessionAsync();
        if (!IsSuccess(response) || response?.Data?.SessionId == null || response.Data.DeviceId == null)
        {
            throw new InvalidOperationException("Obilet session could not be created.");
        }

        session.SetString(SessionIdKey, response.Data.SessionId);
        session.SetString(DeviceIdKey, response.Data.DeviceId);

        return new DeviceSessionDto
        {
            SessionId = response.Data.SessionId,
            DeviceId = response.Data.DeviceId
        };
    }

    public async Task<ApiResponse<T>?> ExecuteWithSessionAsync<T>(
        HttpContext httpContext,
        Func<DeviceSessionDto, Task<ApiResponse<T>?>> action)
    {
        var deviceSession = await GetOrCreateAsync(httpContext);
        var response = await action(deviceSession);

        if (!IsSuccess(response))
        {
            ClearSession(httpContext);
            deviceSession = await GetOrCreateAsync(httpContext);
            response = await action(deviceSession);
        }

        return response;
    }

    private static bool IsSuccess<T>(ApiResponse<T>? response)
    {
        return response != null &&
               string.Equals(response.Status, "Success", StringComparison.OrdinalIgnoreCase);
    }

    private static void ClearSession(HttpContext httpContext)
    {
        httpContext.Session.Remove(SessionIdKey);
        httpContext.Session.Remove(DeviceIdKey);
    }
}
