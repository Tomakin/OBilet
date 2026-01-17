using OBilet.Models.Obilet;
using OBilet.Models.ViewModels;

namespace OBilet.Services;

public sealed class JourneyService
{
    private readonly ObiletSessionProvider _sessionProvider;
    private readonly ObiletClient _obiletClient;

    public JourneyService(ObiletSessionProvider sessionProvider, ObiletClient obiletClient)
    {
        _sessionProvider = sessionProvider;
        _obiletClient = obiletClient;
    }

    public async Task<JourneyServiceResult> GetJourneysAsync(
        HttpContext httpContext,
        int originId,
        int destinationId,
        DateOnly departureDate)
    {
        ApiResponse<List<JourneyListItemDto>>? response;

        try
        {
            response = await _sessionProvider.ExecuteWithSessionAsync(
                httpContext,
                session => _obiletClient.GetJourneysAsync(session, originId, destinationId, departureDate));
        }
        catch
        {
            return JourneyServiceResult.Failed("Seferler yüklenemedi. Lütfen tekrar deneyin.");
        }

        if (response == null || !string.Equals(response.Status, "Success", StringComparison.OrdinalIgnoreCase))
        {
            return JourneyServiceResult.Failed("Seferler yüklenemedi. Lütfen tekrar deneyin.");
        }

        if (response.Data == null)
        {
            return JourneyServiceResult.Failed("Seferler yüklenemedi. Lütfen tekrar deneyin.");
        }

        var cards = new List<JourneyCardViewModel>();
        foreach (var item in response.Data)
        {
            if (item.Journey == null)
            {
                continue;
            }

            var features = (item.Features ?? new List<FeatureDto>())
                .OrderBy(f => f.Priority ?? int.MaxValue)
                .ThenBy(f => f.Id)
                .Take(6)
                .Select(f => new JourneyFeatureViewModel
                {
                    Id = f.Id,
                    Priority = f.Priority
                })
                .ToList();

            cards.Add(new JourneyCardViewModel
            {
                JourneyId = item.Id,
                PartnerId = item.PartnerId,
                PartnerName = string.IsNullOrWhiteSpace(item.PartnerName) ? "Bilinmiyor" : item.PartnerName,
                OriginName = item.Journey.Origin ?? item.OriginLocation,
                DestinationName = item.Journey.Destination ?? item.DestinationLocation,
                Departure = item.Journey.Departure,
                Arrival = item.Journey.Arrival,
                PriceAmount = item.Journey.InternetPrice,
                PriceCurrency = item.Journey.Currency,
                Features = features
            });
        }

        return JourneyServiceResult.Success(cards);
    }
}

public sealed class JourneyServiceResult
{
    private JourneyServiceResult()
    {
    }

    public bool IsSuccess { get; private set; }
    public string? ErrorMessage { get; private set; }
    public List<JourneyCardViewModel> Journeys { get; private set; } = new();

    public static JourneyServiceResult Success(List<JourneyCardViewModel> journeys)
    {
        return new JourneyServiceResult
        {
            IsSuccess = true,
            Journeys = journeys
        };
    }

    public static JourneyServiceResult Failed(string message)
    {
        return new JourneyServiceResult
        {
            IsSuccess = false,
            ErrorMessage = message
        };
    }
}
