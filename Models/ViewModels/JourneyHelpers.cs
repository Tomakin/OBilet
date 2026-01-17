using System.Text;

namespace OBilet.Models.ViewModels;

public static class JourneyHelpers
{
    public static string BuildPartnerLogoUrl(int? partnerId)
    {
        return partnerId.HasValue
            ? $"https://s3.eu-central-1.amazonaws.com/static.obilet.com/images/partner/{partnerId}-sm.png"
            : string.Empty;
    }

    public static string BuildFeatureIconUrl(int featureId)
    {
        return $"https://s3.eu-central-1.amazonaws.com/static.obilet.com/images/feature/{featureId}.svg";
    }

    public static string BuildObiletRedirectUrl(int originId, int destinationId, string date, int? journeyId)
    {
        if (!journeyId.HasValue)
        {
            return string.Empty;
        }

        return $"https://www.obilet.com/seferler/{originId}-{destinationId}/{date}/{journeyId}";
    }

    public static bool IsNextDay(DateTime? departure, DateTime? arrival)
    {
        if (!departure.HasValue || !arrival.HasValue)
        {
            return false;
        }

        return arrival.Value.Date > departure.Value.Date;
    }

    public static string BuildPartnerInitials(string? partnerName)
    {
        if (string.IsNullOrWhiteSpace(partnerName))
        {
            return "?";
        }

        var parts = partnerName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var builder = new StringBuilder();

        foreach (var part in parts)
        {
            builder.Append(char.ToUpperInvariant(part[0]));
            if (builder.Length >= 2)
            {
                break;
            }
        }

        return builder.Length == 0 ? "?" : builder.ToString();
    }
}
