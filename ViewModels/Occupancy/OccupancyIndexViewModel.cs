namespace medmaptr_admin.ViewModels.Occupancy;

public class OccupancyItemViewModel
{
    public int HospitalId { get; init; }
    public int SubDepartmentId { get; init; }
    public string HospitalName { get; init; } = string.Empty;
    public string SubDepartmentName { get; init; } = string.Empty;
    public double OccupancyRate { get; init; }

    public int OccupancyPercent => (int)Math.Round(OccupancyRate * 100);

    public string StatusColorClass
    {
        get
        {
            if (OccupancyRate >= 0.85) return "red";
            if (OccupancyRate >= 0.7) return "amber";
            return "green";
        }
    }
}

public class HospitalOccupancyViewModel
{
    public int HospitalId { get; init; }
    public string HospitalName { get; init; } = string.Empty;
    public List<OccupancyItemViewModel> Departments { get; init; } = new();
    
    // Helper to calculate hospital average
    public int AverageOccupancy => Departments.Any() 
        ? (int)Math.Round(Departments.Average(d => d.OccupancyRate) * 100) 
        : 0;
}

public class OccupancyIndexViewModel
{
    // Changed from flat Records to grouped Hospitals
    public IReadOnlyList<HospitalOccupancyViewModel> Hospitals { get; init; } = Array.Empty<HospitalOccupancyViewModel>();

    public int SystemOccupancyPercent { get; init; }
    public int CriticalCount { get; init; }

    public int PageNumber { get; set; }
    public int TotalPages { get; set; }
    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;
}

