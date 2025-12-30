using medmaptr_admin.Models.Backend;

namespace medmaptr_admin.ViewModels.Cities;

public class CitiesIndexViewModel
{
    public IReadOnlyList<CityDto> Cities { get; set; } = Array.Empty<CityDto>();
    public CityDto? SelectedCity { get; set; }
    public IReadOnlyList<DistrictDto> SelectedCityDistricts { get; set; } = Array.Empty<DistrictDto>();
}
