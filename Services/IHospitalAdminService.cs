
using medmaptr_admin.ViewModels.Hospitals;

namespace medmaptr_admin.Services;

public interface IHospitalAdminService
{
    Task<HospitalListViewModel> GetListViewModelAsync(int page, string? searchTerm, int? selectedCityId, string? selectedType, CancellationToken cancellationToken);
    Task<HospitalEditViewModel> GetCreateModelAsync(CancellationToken cancellationToken);
    Task<HospitalEditViewModel?> GetEditModelAsync(int id, CancellationToken cancellationToken);
    Task<bool> CreateAsync(HospitalEditViewModel model, CancellationToken cancellationToken);
    Task<bool> UpdateAsync(int id, HospitalEditViewModel model, CancellationToken cancellationToken);
    Task DeleteAsync(int id, CancellationToken cancellationToken);
    Task PopulateLookupsAsync(HospitalEditViewModel model, CancellationToken cancellationToken);
}
