using System.ComponentModel.DataAnnotations;
using medmaptr_admin.Models.Backend;

namespace medmaptr_admin.ViewModels.Hospitals;

public class HospitalEditViewModel
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    public HospitalType Type { get; set; }

    public string? Phone { get; set; }

    public double Lat { get; set; }

    public double Lon { get; set; }

    [Required]
    public int DistrictId { get; set; }

    public int? CityId { get; set; }

    public List<int> SelectedSubDepartmentIds { get; set; } = new();

    public IReadOnlyList<CityDto> Cities { get; set; } = Array.Empty<CityDto>();
    public IReadOnlyList<DistrictDto> Districts { get; set; } = Array.Empty<DistrictDto>();
    public IReadOnlyList<DepartmentDto> Departments { get; set; } = Array.Empty<DepartmentDto>();
    public IReadOnlyList<SubDepartmentDto> SubDepartments { get; set; } = Array.Empty<SubDepartmentDto>();
}

