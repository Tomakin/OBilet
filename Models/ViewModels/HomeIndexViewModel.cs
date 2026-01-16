using OBilet.Models.Obilet;

namespace OBilet.Models.ViewModels;

public sealed class HomeIndexViewModel
{
    public List<LocationDto> Locations { get; set; } = new();
    public LocationDto? DefaultOrigin { get; set; }
    public LocationDto? DefaultDestination { get; set; }
    public string DefaultDepartureDate { get; set; } = string.Empty;
    public string? ErrorMessage { get; set; }
}
