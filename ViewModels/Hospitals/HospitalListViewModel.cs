using Microsoft.AspNetCore.Mvc.Rendering;
using medmaptr_admin.Models.Backend;

namespace medmaptr_admin.ViewModels.Hospitals;

public class HospitalListItemViewModel
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string CityName { get; init; } = string.Empty;
    public string DistrictName { get; init; } = string.Empty;
    public HospitalType Type { get; init; }
    public string TypeDisplay => Type.GetDisplayName();
    public string? Phone { get; init; }
    public double Lat { get; init; }
    public double Lon { get; init; }
    public double? OccupancyRate { get; init; }

    public int? OccupancyPercent =>
        OccupancyRate.HasValue ? (int)Math.Round(OccupancyRate.Value * 100) : null;

    public string OccupancyStatus
    {
        get
        {
            if (!OccupancyRate.HasValue)
            {
                return "Unknown";
            }

            var rate = OccupancyRate.Value;
            if (rate >= 0.85)
            {
                return "Critical";
            }

            if (rate >= 0.7)
            {
                return "High";
            }

            if (rate >= 0.4)
            {
                return "Normal";
            }

            return "Low";
        }
    }
}

public class HospitalListViewModel
{
    public IReadOnlyList<HospitalListItemViewModel> Hospitals { get; init; } = Array.Empty<HospitalListItemViewModel>();
    public int PageNumber { get; set; }
    public int TotalPages { get; set; }
    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;

    // Filters
    public string? SearchTerm { get; set; }
    public int? SelectedCityId { get; set; }
    public string? SelectedType { get; set; }

    // Lookups
    public List<CityDto> Cities { get; set; } = new();
    public IEnumerable<SelectListItem> Types { get; set; } =
        Enum.GetValues<HospitalType>()
            .Select(t => new SelectListItem
            {
                Value = t.ToString(),
                Text = t.GetDisplayName()
            })
            .ToList();
}
