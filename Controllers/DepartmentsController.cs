using medmaptr_admin.Services;
using medmaptr_admin.ViewModels.Departments;
using Microsoft.AspNetCore.Mvc;

namespace medmaptr_admin.Controllers;

public class DepartmentsController : Controller
{
    private readonly IDepartmentAdminService _departmentService;

    public DepartmentsController(IDepartmentAdminService departmentService)
    {
        _departmentService = departmentService;
    }

    public async Task<IActionResult> Index(string? searchTerm, CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Departments";
        var vm = await _departmentService.GetIndexViewModelAsync(searchTerm, cancellationToken);
        return View(vm);
    }
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateDepartmentViewModel model, CancellationToken cancellationToken)
    {
        var result = await _departmentService.CreateAsync(model, cancellationToken);
        return result ? Ok() : StatusCode(500);
    }

    [HttpPost]
    public async Task<IActionResult> Update(int id, [FromBody] DepartmentUpdateRequest request, CancellationToken cancellationToken)
    {
        if (request == null) return BadRequest();
        var result = await _departmentService.UpdateAsync(id, request, cancellationToken);
        return result ? Ok() : StatusCode(500);
    }

    [HttpDelete]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await _departmentService.DeleteAsync(id, cancellationToken);
        return result ? Ok() : StatusCode(500);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateSub(int id, [FromBody] SubDepartmentUpdateRequest request, CancellationToken cancellationToken)
    {
        if (request == null) return BadRequest();
        var result = await _departmentService.UpdateSubAsync(id, request, cancellationToken);
        return result ? Ok() : StatusCode(500);
    }

    [HttpDelete]
    public async Task<IActionResult> DeleteSub(int id, CancellationToken cancellationToken)
    {
        var result = await _departmentService.DeleteSubAsync(id, cancellationToken);
        return result ? Ok() : StatusCode(500);
    }
}
