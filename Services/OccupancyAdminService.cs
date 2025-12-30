using medmaptr_admin.ViewModels.Occupancy;

namespace medmaptr_admin.Services;

public class OccupancyAdminService : IOccupancyAdminService
{
    private readonly BackendApiClient _apiClient;
    private const int PageSize = 1;

    public OccupancyAdminService(BackendApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<OccupancyIndexViewModel> GetIndexViewModelAsync(int page, CancellationToken cancellationToken)
    {
        var hospitalsTask = _apiClient.GetHospitalsAsync(page, PageSize, cancellationToken);
        var subDepartmentsTask = _apiClient.GetSubDepartmentsAsync(cancellationToken);
        var occupanciesTask = _apiClient.GetOccupanciesAsync(cancellationToken);

        await Task.WhenAll(hospitalsTask, subDepartmentsTask, occupanciesTask);

        var pagedHospitals = hospitalsTask.Result;
        var occupancies = occupanciesTask.Result;
        var subDepartments = subDepartmentsTask.Result;

        var subsById = subDepartments.ToDictionary(s => s.Id);

        var hospitalViewModels = new List<HospitalOccupancyViewModel>();

        foreach (var hospital in pagedHospitals.Items)
        {
            var hospitalOccupancies = occupancies
                .Where(o => o.HospitalId == hospital.Id)
                .Select(o =>
                {
                    subsById.TryGetValue(o.SubDepartmentId, out var sub);
                    return new OccupancyItemViewModel
                    {
                        HospitalId = o.HospitalId,
                        SubDepartmentId = o.SubDepartmentId,
                        HospitalName = hospital.Name,
                        SubDepartmentName = sub?.Name ?? $"Sub #{o.SubDepartmentId}",
                        OccupancyRate = o.OccupancyRate,
                    };
                })
                .OrderBy(r => r.SubDepartmentName)
                .ToList();

            hospitalViewModels.Add(new HospitalOccupancyViewModel
            {
                HospitalId = hospital.Id,
                HospitalName = hospital.Name,
                Departments = hospitalOccupancies
            });
        }

        var globalAvgRate = occupancies.Count > 0 ? occupancies.Average(r => r.OccupancyRate) : 0;
        var globalCriticalCount = occupancies.Count(r => r.OccupancyRate >= 0.85);

        return new OccupancyIndexViewModel
        {
            Hospitals = hospitalViewModels,
            SystemOccupancyPercent = (int)Math.Round(globalAvgRate * 100),
            CriticalCount = globalCriticalCount,
            PageNumber = pagedHospitals.PageNumber,
            TotalPages = pagedHospitals.TotalPages
        };
    }

    public async Task<bool> UpdateAsync(UpdateOccupancyViewModel model, CancellationToken cancellationToken)
    {
        if (model.TotalBeds is null || model.TotalBeds <= 0)
        {
            return false;
        }

        var occupied = Math.Clamp(model.OccupiedBeds ?? 0, 0, model.TotalBeds.Value);
        var success = await _apiClient.UpdateOccupancyAsync(
            model.HospitalId,
            model.SubDepartmentId,
            model.TotalBeds,
            occupied,
            null,
            cancellationToken);

        return success;
    }
}
