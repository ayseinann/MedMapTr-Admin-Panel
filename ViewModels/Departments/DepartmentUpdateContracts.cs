namespace medmaptr_admin.ViewModels.Departments;

public class DepartmentUpdateRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
}

public class SubDepartmentUpdateRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public int MainDepartmentId { get; set; }
}
