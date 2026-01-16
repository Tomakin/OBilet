using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using OBilet.Models.Obilet;
using OBilet.Models.ViewModels;
using OBilet.Services;

namespace OBilet.Controllers;

public class JourneysController : Controller
{
    private readonly ObiletSessionProvider _sessionProvider;
    private readonly ObiletClient _obiletClient;

    public JourneysController(ObiletSessionProvider sessionProvider, ObiletClient obiletClient)
    {
        _sessionProvider = sessionProvider;
        _obiletClient = obiletClient;
    }

    [HttpGet("/journeys")]
    public async Task<IActionResult> Index(int originId, int destinationId, string date)
    {
        var viewModel = new JourneyIndexViewModel
        {
            OriginId = originId,
            DestinationId = destinationId,
            Date = date,
            DisplayDate = date
        };

        if (originId == destinationId)
        {
            viewModel.ErrorMessage = "Kalkış ve varış noktaları aynı olamaz.";
            return View(viewModel);
        }

        if (!DateOnly.TryParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var departureDate))
        {
            viewModel.ErrorMessage = "Geçerli bir tarih seçin.";
            return View(viewModel);
        }

        if (departureDate < DateOnly.FromDateTime(DateTime.Today))
        {
            viewModel.ErrorMessage = "Tarih bugünden önce olamaz.";
            return View(viewModel);
        }

        ApiResponse<List<JourneyListItemDto>>? response;
        try
        {
            response = await _sessionProvider.ExecuteWithSessionAsync(
                HttpContext,
                session => _obiletClient.GetJourneysAsync(session, originId, destinationId, departureDate));
        }
        catch
        {
            viewModel.ErrorMessage = "Seferler yüklenemedi. Lütfen tekrar deneyin.";
            return View(viewModel);
        }

        if (response?.Data == null)
        {
            viewModel.ErrorMessage = "Seferler yüklenemedi. Lütfen tekrar deneyin.";
            return View(viewModel);
        }

        viewModel.Journeys = response.Data;
        var firstItem = viewModel.Journeys.FirstOrDefault();
        if (firstItem != null)
        {
            viewModel.Header = $"{firstItem.OriginLocation ?? firstItem.Journey?.Origin} - {firstItem.DestinationLocation ?? firstItem.Journey?.Destination}";
        }
        else
        {
            viewModel.Header = $"{originId} - {destinationId}";
        }

        viewModel.DisplayDate = departureDate.ToString("dd.MM.yyyy");

        return View(viewModel);
    }
}
