using OBilet.Models.Obilet;

namespace OBilet.Models.ViewModels;

public sealed class JourneyIndexViewModel
{
    public int OriginId { get; set; }
    public int DestinationId { get; set; }
    public string Date { get; set; } = string.Empty;
    public string DisplayDate { get; set; } = string.Empty;
    public string? Header { get; set; }
    public List<JourneyListItemDto> Journeys { get; set; } = new();
    public string? ErrorMessage { get; set; }
}
