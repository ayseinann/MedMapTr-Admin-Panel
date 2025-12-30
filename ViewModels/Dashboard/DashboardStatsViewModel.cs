namespace medmaptr_admin.ViewModels.Dashboard;

public class DashboardStatsViewModel
{
    public int ActiveHospitals { get; init; }
    
    // Bed Stats
    public int BedAvailability { get; init; }
    public double BedAvailabilityChange { get; init; } // Placeholder or calculated
    public int TotalCapacity { get; init; }

    // Department Load (Category -> Percent 0-100)
    public double EmergencyLoad { get; init; }
    public double SurgeryLoad { get; init; }
    public double PediatricsLoad { get; init; }

    // Trend (7 days, last is today) - Percent 0-100
    public List<int> OccupancyTrend { get; init; } = new();
}
