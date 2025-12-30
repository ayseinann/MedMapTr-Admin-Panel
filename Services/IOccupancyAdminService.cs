using medmaptr_admin.ViewModels.Occupancy;

namespace medmaptr_admin.Services;

public interface IOccupancyAdminService
{
    Task<OccupancyIndexViewModel> GetIndexViewModelAsync(int page, CancellationToken cancellationToken);
    Task<bool> UpdateAsync(UpdateOccupancyViewModel model, CancellationToken cancellationToken);
}
