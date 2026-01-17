using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using OBilet.Models.ViewModels;
using OBilet.Services;

namespace OBilet.Controllers;

public class JourneysController : Controller
{
    private readonly JourneyService _journeyService;

    public JourneysController(JourneyService journeyService)
    {
        _journeyService = journeyService;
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

        var result = await _journeyService.GetJourneysAsync(HttpContext, originId, destinationId, departureDate);
        if (!result.IsSuccess)
        {
            viewModel.ErrorMessage = result.ErrorMessage ?? "Seferler yüklenemedi. Lütfen tekrar deneyin.";
            return View(viewModel);
        }

        viewModel.Journeys = result.Journeys;
        var firstItem = viewModel.Journeys.FirstOrDefault();
        if (firstItem != null)
        {
            viewModel.Header = $"{firstItem.OriginName} - {firstItem.DestinationName}";
        }
        else
        {
            viewModel.Header = $"{originId} - {destinationId}";
        }

        viewModel.DisplayDate = departureDate.ToString("dd.MM.yyyy");

        return View(viewModel);
    }
}
