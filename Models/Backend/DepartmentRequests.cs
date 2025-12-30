namespace medmaptr_admin.Models.Backend;

public class DepartmentCreateRequest
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
}

public class DepartmentUpdateRequest : DepartmentCreateRequest
{
}

