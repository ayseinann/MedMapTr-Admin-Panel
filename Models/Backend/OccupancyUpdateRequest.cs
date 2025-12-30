namespace medmaptr_admin.Models.Backend;

public class OccupancyUpdateRequest
{
    public double? OccupancyRate { get; set; }
    public int? TotalBeds { get; set; }
    public int? OccupiedBeds { get; set; }
}
