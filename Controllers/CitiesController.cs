using medmaptr_admin.Services;
using medmaptr_admin.ViewModels.Cities;
using Microsoft.AspNetCore.Mvc;

namespace medmaptr_admin.Controllers;

public class CitiesController : Controller
{
    private readonly BackendApiClient _apiClient;

    public CitiesController(BackendApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<IActionResult> Index(int? cityId, CancellationToken cancellationToken)
    {
        ViewData["Title"] = "City & District Registry";

        var cities = await _apiClient.GetCitiesAsync(cancellationToken);
        
        var selectedCity = cityId.HasValue 
            ? cities.FirstOrDefault(c => c.Id == cityId.Value) 
            : cities.FirstOrDefault();

        var districts = Array.Empty<medmaptr_admin.Models.Backend.DistrictDto>();
        
        if (selectedCity != null)
        {
            var allDistricts = await _apiClient.GetDistrictsAsync(cancellationToken);
            districts = allDistricts.Where(d => d.CityId == selectedCity.Id).ToArray();
        }

        var viewModel = new CitiesIndexViewModel
        {
            Cities = cities,
            SelectedCity = selectedCity,
            SelectedCityDistricts = districts
        };

        return View(viewModel);
    }
}
