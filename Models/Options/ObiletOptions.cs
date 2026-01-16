namespace OBilet.Models.Options;

public sealed class ObiletOptions
{
    public string BaseUrl { get; set; } = "https://v2-api.obilet.com";
    public string AuthHeaderValue { get; set; } = "Basic JEcYcEMyantZV095WVc3G2JtVjNZbWx1";
    public string Language { get; set; } = "tr-TR";
    public int DeviceType { get; set; } = 1;
    public string ConnectionIp { get; set; } = "165.114.41.21";
    public string ConnectionPort { get; set; } = "5117";
    public string BrowserName { get; set; } = "Chrome";
    public string BrowserVersion { get; set; } = "47.0.0.12";
}
