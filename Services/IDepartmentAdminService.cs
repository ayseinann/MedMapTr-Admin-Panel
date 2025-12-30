using medmaptr_admin.ViewModels.Departments;

namespace medmaptr_admin.Services;

public interface IDepartmentAdminService
{
    Task<DepartmentsIndexViewModel> GetIndexViewModelAsync(string? searchTerm, CancellationToken cancellationToken);
    Task<bool> CreateAsync(CreateDepartmentViewModel model, CancellationToken cancellationToken);
    Task<bool> UpdateAsync(int id, DepartmentUpdateRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
    Task<bool> UpdateSubAsync(int id, SubDepartmentUpdateRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteSubAsync(int id, CancellationToken cancellationToken);
}
