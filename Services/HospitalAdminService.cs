using medmaptr_admin.Models.Backend;
using medmaptr_admin.ViewModels.Hospitals;

namespace medmaptr_admin.Services;

public class HospitalAdminService : IHospitalAdminService
{
    private readonly BackendApiClient _apiClient;
    private const int PageSize = 10;

    public HospitalAdminService(BackendApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<HospitalListViewModel> GetListViewModelAsync(int page, string? searchTerm, int? selectedCityId, string? selectedType, CancellationToken cancellationToken)
    {
        var allHospitalsTask = _apiClient.GetAllHospitalsAsync(cancellationToken);
        var districtsTask = _apiClient.GetDistrictsAsync(cancellationToken);
        var citiesTask = _apiClient.GetCitiesAsync(cancellationToken);
        var occupanciesTask = _apiClient.GetOccupanciesAsync(cancellationToken);

        await Task.WhenAll(allHospitalsTask, districtsTask, citiesTask, occupanciesTask);

        var allHospitals = allHospitalsTask.Result;
        var districts = districtsTask.Result;
        var cities = citiesTask.Result;
        var occupancies = occupanciesTask.Result;

        var districtById = districts.ToDictionary(d => d.Id);
        var cityById = cities.ToDictionary(c => c.Id);

        var filteredHospitals = allHospitals.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            filteredHospitals = filteredHospitals.Where(h =>
            {
                if (h.Name.Contains(term, StringComparison.OrdinalIgnoreCase)) return true;
                if (h.Id.ToString().Contains(term, StringComparison.OrdinalIgnoreCase)) return true;

                if (!districtById.TryGetValue(h.DistrictId, out var district))
                {
                    return false;
                }

                if (district.Name.Contains(term, StringComparison.OrdinalIgnoreCase)) return true;

                return cityById.TryGetValue(district.CityId, out var city)
                       && city.Name.Contains(term, StringComparison.OrdinalIgnoreCase);
            });
        }

        if (selectedCityId.HasValue)
        {
            filteredHospitals = filteredHospitals.Where(h =>
                districtById.TryGetValue(h.DistrictId, out var d) && d.CityId == selectedCityId.Value);
        }

        if (!string.IsNullOrWhiteSpace(selectedType))
        {
            filteredHospitals = filteredHospitals.Where(h =>
                h.Type.ToString().Equals(selectedType, StringComparison.OrdinalIgnoreCase));
        }

        var filteredList = filteredHospitals.ToList();
        var totalCount = filteredList.Count;
        var totalPages = (int)Math.Ceiling(totalCount / (double)PageSize);
        if (page < 1) page = 1;
        if (page > totalPages && totalPages > 0) page = totalPages;

        var pagedItems = filteredList
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .ToList();

        var avgOccupancyByHospital = occupancies
            .GroupBy(x => x.HospitalId)
            .ToDictionary(g => g.Key, g => g.Average(x => x.OccupancyRate));

        var items = pagedItems.Select(h =>
        {
            districtById.TryGetValue(h.DistrictId, out var district);
            var cityName = district != null && cityById.TryGetValue(district.CityId, out var city)
                ? city.Name
                : string.Empty;

            avgOccupancyByHospital.TryGetValue(h.Id, out var avgOcc);

            return new HospitalListItemViewModel
            {
                Id = h.Id,
                Name = h.Name,
                Type = h.Type,
                Phone = h.Phone,
                Lat = h.Lat,
                Lon = h.Lon,
                DistrictName = district?.Name ?? string.Empty,
                CityName = cityName,
                OccupancyRate = avgOccupancyByHospital.ContainsKey(h.Id) ? avgOcc : null
            };
        }).ToList();

        return new HospitalListViewModel
        {
            Hospitals = items,
            PageNumber = page,
            TotalPages = totalPages,
            SearchTerm = searchTerm,
            SelectedCityId = selectedCityId,
            SelectedType = selectedType,
            Cities = cities.OrderBy(c => c.Name).ToList()
        };
    }

    public async Task<HospitalEditViewModel> GetCreateModelAsync(CancellationToken cancellationToken)
    {
        var model = new HospitalEditViewModel();
        await PopulateLookupsAsync(model, cancellationToken);
        return model;
    }

    public async Task<HospitalEditViewModel?> GetEditModelAsync(int id, CancellationToken cancellationToken)
    {
        var hospital = await _apiClient.GetHospitalAsync(id, cancellationToken);
        if (hospital is null) return null;

        var model = new HospitalEditViewModel
        {
            Id = hospital.Id,
            Name = hospital.Name,
            Type = hospital.Type,
            Phone = hospital.Phone,
            Lat = hospital.Lat,
            Lon = hospital.Lon,
            DistrictId = hospital.DistrictId,
            SelectedSubDepartmentIds = hospital.SubDepartmentIds.ToList()
        };

        await PopulateLookupsAsync(model, cancellationToken);
        return model;
    }

    public async Task<bool> CreateAsync(HospitalEditViewModel model, CancellationToken cancellationToken)
    {
        var request = new HospitalCreateRequest
        {
            Name = model.Name,
            Type = model.Type,
            Phone = model.Phone,
            Lat = model.Lat,
            Lon = model.Lon,
            DistrictId = model.DistrictId,
            SubDepartmentIds = model.SelectedSubDepartmentIds ?? new List<int>()
        };

        var created = await _apiClient.CreateHospitalAsync(request, cancellationToken);
        return created != null;
    }

    public async Task<bool> UpdateAsync(int id, HospitalEditViewModel model, CancellationToken cancellationToken)
    {
        var request = new HospitalUpdateRequest
        {
            Name = model.Name,
            Type = model.Type,
            Phone = model.Phone,
            Lat = model.Lat,
            Lon = model.Lon,
            DistrictId = model.DistrictId,
            SubDepartmentIds = model.SelectedSubDepartmentIds ?? new List<int>()
        };

        return await _apiClient.UpdateHospitalAsync(id, request, cancellationToken);
    }

    public Task DeleteAsync(int id, CancellationToken cancellationToken) =>
        _apiClient.DeleteHospitalAsync(id, cancellationToken);

    public async Task PopulateLookupsAsync(HospitalEditViewModel model, CancellationToken cancellationToken)
    {
        var citiesTask = _apiClient.GetCitiesAsync(cancellationToken);
        var districtsTask = _apiClient.GetDistrictsAsync(cancellationToken);
        var departmentsTask = _apiClient.GetDepartmentsAsync(cancellationToken);
        var subDepartmentsTask = _apiClient.GetSubDepartmentsAsync(cancellationToken);

        await Task.WhenAll(citiesTask, districtsTask, departmentsTask, subDepartmentsTask);

        model.Cities = citiesTask.Result;
        model.Districts = districtsTask.Result;
        model.Departments = departmentsTask.Result;
        model.SubDepartments = subDepartmentsTask.Result;

        var district = model.Districts.FirstOrDefault(d => d.Id == model.DistrictId);
        model.CityId = district?.CityId;
    }
}
