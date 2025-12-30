namespace medmaptr_admin.Models.Backend;

public class OccupancyRecordDto
{
    public int Id { get; set; }
    public int HospitalId { get; set; }
    public int SubDepartmentId { get; set; }
    public double OccupancyRate { get; set; }
}

