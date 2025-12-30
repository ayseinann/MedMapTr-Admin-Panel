using medmaptr_admin.Models.Backend;

namespace medmaptr_admin.ViewModels.Departments;

public class DepartmentHierarchyItemViewModel
{
    public DepartmentDto Department { get; init; } = new();
    public IReadOnlyList<SubDepartmentDto> SubDepartments { get; init; } = Array.Empty<SubDepartmentDto>();
}

public class DepartmentsIndexViewModel
{
    public IReadOnlyList<DepartmentHierarchyItemViewModel> Departments { get; init; } =
        Array.Empty<DepartmentHierarchyItemViewModel>();
        
    public string? SearchTerm { get; set; }
}

