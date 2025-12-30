using medmaptr_admin.Services;
using medmaptr_admin.ViewModels.Hospitals;
using Microsoft.AspNetCore.Mvc;

namespace medmaptr_admin.Controllers;

public class HospitalsController : Controller
{
    private readonly IHospitalAdminService _hospitalService;

    public HospitalsController(IHospitalAdminService hospitalService)
    {
        _hospitalService = hospitalService;
    }

    public async Task<IActionResult> Index(
        int page = 1, 
        string? searchTerm = null, 
        int? selectedCityId = null, 
        string? selectedType = null,
        CancellationToken cancellationToken = default)
    {
        ViewData["Title"] = "Hospitals";
        var vm = await _hospitalService.GetListViewModelAsync(page, searchTerm, selectedCityId, selectedType, cancellationToken);
        return View(vm);
    }

    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        var model = await _hospitalService.GetCreateModelAsync(cancellationToken);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(HospitalEditViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await _hospitalService.PopulateLookupsAsync(model, cancellationToken);
            return View(model);
        }

        var created = await _hospitalService.CreateAsync(model, cancellationToken);
        if (!created)
        {
            ModelState.AddModelError(string.Empty, "Hospital creation failed.");
            await _hospitalService.PopulateLookupsAsync(model, cancellationToken);
            return View(model);
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var hospital = await _hospitalService.GetEditModelAsync(id, cancellationToken);
        if (hospital is null)
        {
            return NotFound();
        }

        return View(hospital);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, HospitalEditViewModel model, CancellationToken cancellationToken)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            await _hospitalService.PopulateLookupsAsync(model, cancellationToken);
            return View(model);
        }

        var updated = await _hospitalService.UpdateAsync(id, model, cancellationToken);
        if (!updated)
        {
            ModelState.AddModelError(string.Empty, "Hospital update failed.");
            await _hospitalService.PopulateLookupsAsync(model, cancellationToken);
            return View(model);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await _hospitalService.DeleteAsync(id, cancellationToken);
        return RedirectToAction(nameof(Index));
    }
}
