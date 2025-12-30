namespace medmaptr_admin.ViewModels.Occupancy;

public class UpdateOccupancyViewModel
{
    public int HospitalId { get; set; }
    public int SubDepartmentId { get; set; }
    public int? TotalBeds { get; set; }
    public int? OccupiedBeds { get; set; }
    public double? OccupancyRate { get; set; }
}
