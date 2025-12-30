namespace medmaptr_admin.Models.Backend;

public class SubDepartmentCreateRequest
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public int MainDepartmentId { get; set; }
}

public class SubDepartmentUpdateRequest : SubDepartmentCreateRequest
{
}

