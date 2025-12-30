using Microsoft.AspNetCore.Mvc;

namespace medmaptr_admin.Controllers;

public class DashboardController : Controller
{
    private readonly medmaptr_admin.Services.BackendApiClient _apiClient;

    public DashboardController(medmaptr_admin.Services.BackendApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        // 1. Fetch all data
        var hospitalsTask = _apiClient.GetAllHospitalsAsync(cancellationToken);
        var subDepartmentsTask = _apiClient.GetSubDepartmentsAsync(cancellationToken);
        var occupanciesTask = _apiClient.GetOccupanciesAsync(cancellationToken);

        await Task.WhenAll(hospitalsTask, subDepartmentsTask, occupanciesTask);

        var hospitals = hospitalsTask.Result;
        var subDepartments = subDepartmentsTask.Result;
        var occupancies = occupanciesTask.Result;

        // 2. Calculate Stats
        
        // Active Hospitals
        var activeHospitals = hospitals.Count;

        // Bed Stats: random capacity between 5-40 beds per sub-department
        const int minBedsPerDept = 5;
        const int maxBedsPerDept = 40;
        var rng = new Random();
        var validSubDeptIds = subDepartments.Select(s => s.Id).ToHashSet();
        var capacityBySubDept = validSubDeptIds.ToDictionary(id => id, _ => rng.Next(minBedsPerDept, maxBedsPerDept + 1));
        var totalCapacity = capacityBySubDept.Values.Sum();

        var validOccupancies = occupancies
            .Where(o => validSubDeptIds.Contains(o.SubDepartmentId))
            .DistinctBy(o => o.SubDepartmentId)
            .ToList();

        var totalOccupiedBeds = validOccupancies.Sum(o =>
        {
            var capacity = capacityBySubDept[o.SubDepartmentId];
            return (int)Math.Round(o.OccupancyRate * capacity);
        });
        var bedAvailability = totalCapacity - totalOccupiedBeds;
        if (bedAvailability < 0) bedAvailability = 0;

        var emergencyIds = subDepartments
            .Where(s => s.Name.Contains("Acil", StringComparison.OrdinalIgnoreCase) || s.Name.Contains("Emergency", StringComparison.OrdinalIgnoreCase))
            .Select(s => s.Id)
            .ToHashSet();

        var surgeryIds = subDepartments
            .Where(s => s.Name.Contains("Cerrahi", StringComparison.OrdinalIgnoreCase) || s.Name.Contains("Surgery", StringComparison.OrdinalIgnoreCase))
            .Select(s => s.Id)
            .ToHashSet();

        var pediatricsIds = subDepartments
            .Where(s => s.Name.Contains("Çocuk", StringComparison.OrdinalIgnoreCase) || s.Name.Contains("Pediatri", StringComparison.OrdinalIgnoreCase))
            .Select(s => s.Id)
            .ToHashSet();

        double CalculateLoad(HashSet<int> ids)
        {
            if (ids.Count == 0) return 0;
            var relevantOccupancies = validOccupancies.Where(o => ids.Contains(o.SubDepartmentId)).ToList();
            if (relevantOccupancies.Count == 0) return 0;
            return relevantOccupancies.Average(o => o.OccupancyRate) * 100;
        }

        var emergencyLoad = CalculateLoad(emergencyIds);
        var surgeryLoad = CalculateLoad(surgeryIds);
        var pediatricsLoad = CalculateLoad(pediatricsIds);

        var currentSystemAvg = validOccupancies.Count > 0 ? validOccupancies.Average(o => o.OccupancyRate) * 100 : 0;
        var trend = GenerateTrend((int)currentSystemAvg);

        var model = new medmaptr_admin.ViewModels.Dashboard.DashboardStatsViewModel
        {
            ActiveHospitals = activeHospitals,
            BedAvailability = bedAvailability,
            TotalCapacity = totalCapacity,
            EmergencyLoad = emergencyLoad,
            SurgeryLoad = surgeryLoad,
            PediatricsLoad = pediatricsLoad,
            OccupancyTrend = trend
        };

        return View(model);
    }

    private List<int> GenerateTrend(int current)
    {
        var random = new Random();
        var result = new List<int>();
        // Generate 6 previous days
        for (int i = 0; i < 6; i++)
        {
            // Random variation around current +/- 15
            var val = current + random.Next(-15, 15);
            if (val < 0) val = 0;
            if (val > 100) val = 100;
            result.Add(val);
        }
        result.Add(current);
        return result;
    }
}
