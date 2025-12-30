namespace medmaptr_admin.Models.Backend;

public class SubDepartmentDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public int MainDepartmentId { get; set; }
}

