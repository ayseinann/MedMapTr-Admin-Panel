using medmaptr_admin.Services;
using medmaptr_admin.ViewModels.Occupancy;
using Microsoft.AspNetCore.Mvc;

namespace medmaptr_admin.Controllers;

public class OccupancyController : Controller
{
    private readonly IOccupancyAdminService _occupancyService;

    public OccupancyController(IOccupancyAdminService occupancyService)
    {
        _occupancyService = occupancyService;
    }

    public async Task<IActionResult> Index(int page = 1, CancellationToken cancellationToken = default)
    {
        ViewData["Title"] = "Occupancy Management";
        var vm = await _occupancyService.GetIndexViewModelAsync(page, cancellationToken);
        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> Update([FromBody] UpdateOccupancyViewModel model, CancellationToken cancellationToken)
    {
        if (model == null) return BadRequest("Invalid request");
        var result = await _occupancyService.UpdateAsync(model, cancellationToken);

        return result ? Ok() : StatusCode(500, "Failed to update occupancy");
    }
}
