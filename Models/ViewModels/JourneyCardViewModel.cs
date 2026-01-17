namespace OBilet.Models.ViewModels;

public sealed class JourneyCardViewModel
{
    public int? JourneyId { get; set; }
    public int? PartnerId { get; set; }
    public string? PartnerName { get; set; }
    public string? OriginName { get; set; }
    public string? DestinationName { get; set; }
    public DateTime? Departure { get; set; }
    public DateTime? Arrival { get; set; }
    public decimal? PriceAmount { get; set; }
    public string? PriceCurrency { get; set; }
    public List<JourneyFeatureViewModel> Features { get; set; } = new();
}

public sealed class JourneyFeatureViewModel
{
    public int Id { get; set; }
    public int? Priority { get; set; }
}
