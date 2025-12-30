namespace medmaptr_admin.Models.Backend;

public class HospitalDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public double Lat { get; set; }
    public double Lon { get; set; }
    public HospitalType Type { get; set; }
    public int DistrictId { get; set; }
    public string? Phone { get; set; }
    public List<int> SubDepartmentIds { get; set; } = new();
}

