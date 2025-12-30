namespace medmaptr_admin.ViewModels.Departments;

public class CreateDepartmentViewModel
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty; // Not used in backend yet but in UI
    public int? ParentId { get; set; }
    public bool IsActive { get; set; }
}
