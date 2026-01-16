using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using OBilet.Models;
using OBilet.Models.Obilet;
using OBilet.Models.ViewModels;
using OBilet.Services;

namespace OBilet.Controllers;

public class HomeController : Controller
{
    private readonly ObiletSessionProvider _sessionProvider;
    private readonly ObiletClient _obiletClient;

    public HomeController(ObiletSessionProvider sessionProvider, ObiletClient obiletClient)
    {
        _sessionProvider = sessionProvider;
        _obiletClient = obiletClient;
    }

    public async Task<IActionResult> Index()
    {
        var viewModel = new HomeIndexViewModel
        {
            DefaultDepartureDate = DateTime.Today.AddDays(1).ToString("yyyy-MM-dd")
        };

        ApiResponse<List<LocationDto>>? response;
        try
        {
            response = await _sessionProvider.ExecuteWithSessionAsync(
                HttpContext,
                session => _obiletClient.GetBusLocationsAsync(session, null));
        }
        catch
        {
            viewModel.ErrorMessage = "Konumlar yüklenemedi. Lütfen tekrar deneyin.";
            return View(viewModel);
        }

        if (response?.Data == null)
        {
            viewModel.ErrorMessage = "Konumlar yüklenemedi. Lütfen tekrar deneyin.";
            return View(viewModel);
        }

        viewModel.Locations = response.Data;
        if (viewModel.Locations.Count > 0)
        {
            viewModel.DefaultOrigin = viewModel.Locations[0];
        }

        if (viewModel.Locations.Count > 1)
        {
            viewModel.DefaultDestination = viewModel.Locations[1];
        }

        return View(viewModel);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
