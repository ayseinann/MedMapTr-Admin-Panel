
using Backend = medmaptr_admin.Models.Backend;
using medmaptr_admin.ViewModels.Departments;

namespace medmaptr_admin.Services;

public class DepartmentAdminService : IDepartmentAdminService
{
    private readonly BackendApiClient _apiClient;

    public DepartmentAdminService(BackendApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<DepartmentsIndexViewModel> GetIndexViewModelAsync(string? searchTerm, CancellationToken cancellationToken)
    {
        var departmentsTask = _apiClient.GetDepartmentsAsync(cancellationToken);
        var subDepartmentsTask = _apiClient.GetSubDepartmentsAsync(cancellationToken);

        await Task.WhenAll(departmentsTask, subDepartmentsTask);

        var departments = departmentsTask.Result;
        var subDepartments = subDepartmentsTask.Result;

        var subsByMain = subDepartments
            .GroupBy(s => s.MainDepartmentId)
            .ToDictionary(g => g.Key, g => (IReadOnlyList<Backend.SubDepartmentDto>)g.ToList());

        var items = departments.Select(d =>
        {
            subsByMain.TryGetValue(d.Id, out var subs);
            return new DepartmentHierarchyItemViewModel
            {
                Department = d,
                SubDepartments = subs ?? Array.Empty<Backend.SubDepartmentDto>()
            };
        });

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            items = items.Where(i =>
                i.Department.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                i.SubDepartments.Any(s => s.Name.Contains(term, StringComparison.OrdinalIgnoreCase)));
        }

        return new DepartmentsIndexViewModel
        {
            Departments = items.ToList(),
            SearchTerm = searchTerm
        };
    }

    public async Task<bool> CreateAsync(CreateDepartmentViewModel model, CancellationToken cancellationToken)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.Name)) return false;

        var normalizedName = new string(model.Name
            .ToUpperInvariant()
            .Where(char.IsLetterOrDigit)
            .ToArray());

        if (string.IsNullOrWhiteSpace(normalizedName))
        {
            normalizedName = "DEPT";
        }

        var maxLen = Math.Min(normalizedName.Length, 6);
        var code = normalizedName[..maxLen];

        if (model.ParentId.HasValue)
        {
            var req = new Backend.SubDepartmentCreateRequest
            {
                Name = model.Name,
                Code = code + "-SUB",
                MainDepartmentId = model.ParentId.Value
            };
            var result = await _apiClient.CreateSubDepartmentAsync(req, cancellationToken);
            return result != null;
        }
        else
        {
            var req = new Backend.DepartmentCreateRequest
            {
                Name = model.Name,
                Code = code
            };
            var result = await _apiClient.CreateDepartmentAsync(req, cancellationToken);
            return result != null;
        }
    }

    public async Task<bool> UpdateAsync(int id, DepartmentUpdateRequest request, CancellationToken cancellationToken)
    {
        var result = await _apiClient.UpdateDepartmentAsync(id, new Backend.DepartmentUpdateRequest
        {
            Name = request.Name,
            Code = request.Code ?? "UPD"
        }, cancellationToken);
        return result;
    }

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken) =>
        _apiClient.DeleteDepartmentAsync(id, cancellationToken);

    public async Task<bool> UpdateSubAsync(int id, SubDepartmentUpdateRequest request, CancellationToken cancellationToken)
    {
        var result = await _apiClient.UpdateSubDepartmentAsync(id, new Backend.SubDepartmentUpdateRequest
        {
            Name = request.Name,
            Code = request.Code ?? "SUP",
            MainDepartmentId = request.MainDepartmentId
        }, cancellationToken);
        return result;
    }

    public Task<bool> DeleteSubAsync(int id, CancellationToken cancellationToken) =>
        _apiClient.DeleteSubDepartmentAsync(id, cancellationToken);
}
