using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using medmaptr_admin.Models.Backend;

namespace medmaptr_admin.Services;

public class BackendApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly HttpClient _httpClient;
    private readonly ILogger<BackendApiClient> _logger;

    public BackendApiClient(HttpClient httpClient, ILogger<BackendApiClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public Uri? BaseAddress => _httpClient.BaseAddress;

    private bool EnsureBaseAddress()
    {
        if (_httpClient.BaseAddress is null)
        {
            _logger.LogWarning("Backend base URL is not configured.");
            return false;
        }

        return true;
    }

    public async Task<PagedResult<HospitalDto>> GetHospitalsAsync(
        int page = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default)

    {
        if (page < 1)
        {
            page = 1;
        }

        if (pageSize < 1)
        {
            pageSize = 10;
        }

        if (!EnsureBaseAddress())
        {
            return new PagedResult<HospitalDto>
            {
                PageNumber = page,
                PageSize = pageSize,
                TotalCount = 0
            };
        }

        try
        {
            using var response = await _httpClient.GetAsync(
                $"api/hospitals?page={page}&pageSize={pageSize}",
                cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Failed to fetch hospitals. Status: {Status}", response.StatusCode);
                return new PagedResult<HospitalDto>
                {
                    PageNumber = page,
                    PageSize = pageSize,
                    TotalCount = 0
                };
            }

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);

            return document.RootElement.ValueKind switch
            {
                JsonValueKind.Array => BuildPagedFromArray(
                    document.RootElement.Deserialize<List<HospitalDto>>(JsonOptions) ?? new List<HospitalDto>(),
                    page,
                    pageSize),
                JsonValueKind.Object => document.RootElement.Deserialize<PagedResult<HospitalDto>>(JsonOptions) ?? new PagedResult<HospitalDto>
                {
                    PageNumber = page,
                    PageSize = pageSize,
                    TotalCount = 0
                },
                _ => new PagedResult<HospitalDto>
                {
                    PageNumber = page,
                    PageSize = pageSize,
                    TotalCount = 0
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch hospitals from the backend API.");
            return new PagedResult<HospitalDto>
            {
                PageNumber = page,
                PageSize = pageSize,
                TotalCount = 0
            };
        }
    }

    private static PagedResult<HospitalDto> BuildPagedFromArray(
        IReadOnlyList<HospitalDto> hospitals,
        int page,
        int pageSize)
    {
        var totalCount = hospitals.Count;
        var items = hospitals
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return new PagedResult<HospitalDto>
        {
            Items = items,
            PageNumber = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<IReadOnlyList<HospitalDto>> GetAllHospitalsAsync(CancellationToken cancellationToken = default)
    {
        const int pageSize = 250;

        if (!EnsureBaseAddress())
        {
            return Array.Empty<HospitalDto>();
        }

        try
        {
            using var response = await _httpClient.GetAsync(
                $"api/hospitals?page=1&pageSize={pageSize}",
                cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Failed to fetch hospitals. Status: {Status}", response.StatusCode);
                return Array.Empty<HospitalDto>();
            }

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);

            if (document.RootElement.ValueKind == JsonValueKind.Array)
            {
                return document.RootElement.Deserialize<List<HospitalDto>>(JsonOptions) ?? new List<HospitalDto>();
            }

            if (document.RootElement.ValueKind != JsonValueKind.Object)
            {
                return Array.Empty<HospitalDto>();
            }

            var firstPage = document.RootElement.Deserialize<PagedResult<HospitalDto>>(JsonOptions);
            if (firstPage is null)
            {
                return Array.Empty<HospitalDto>();
            }

            var results = firstPage.Items.ToList();
            var totalPages = firstPage.TotalPages;

            for (var page = firstPage.PageNumber + 1; page <= totalPages; page++)
            {
                var next = await GetHospitalsAsync(page, pageSize, cancellationToken);
                results.AddRange(next.Items);
            }

            return results;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch hospitals from the backend API.");
            return Array.Empty<HospitalDto>();
        }
    }

    public async Task<HospitalDto?> GetHospitalAsync(int id, CancellationToken cancellationToken = default)
    {
        if (!EnsureBaseAddress())
        {
            return null;
        }

        try
        {
            return await _httpClient.GetFromJsonAsync<HospitalDto>(
                $"api/hospitals/{id}",
                JsonOptions,
                cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch hospital {HospitalId} from the backend API.", id);
            return null;
        }
    }

    public async Task<HospitalDto?> CreateHospitalAsync(HospitalCreateRequest request, CancellationToken cancellationToken = default)
    {
        if (!EnsureBaseAddress())
        {
            return null;
        }

        try
        {
            var response = await _httpClient.PostAsJsonAsync(
                "api/hospitals",
                request,
                JsonOptions,
                cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Failed to create hospital. Status: {Status}", response.StatusCode);
                return null;
            }

            return await response.Content.ReadFromJsonAsync<HospitalDto>(JsonOptions, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create hospital via backend API.");
            return null;
        }
    }

    public async Task<bool> UpdateHospitalAsync(int id, HospitalUpdateRequest request, CancellationToken cancellationToken = default)
    {
        if (!EnsureBaseAddress())
        {
            return false;
        }

        try
        {
            var response = await _httpClient.PutAsJsonAsync(
                $"api/hospitals/{id}",
                request,
                JsonOptions,
                cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Failed to update hospital {HospitalId}. Status: {Status}", id, response.StatusCode);
                return false;
            }

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update hospital {HospitalId} via backend API.", id);
            return false;
        }
    }

    public async Task<bool> DeleteHospitalAsync(int id, CancellationToken cancellationToken = default)
    {
        if (!EnsureBaseAddress())
        {
            return false;
        }

        try
        {
            var response = await _httpClient.DeleteAsync($"api/hospitals/{id}", cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Failed to delete hospital {HospitalId}. Status: {Status}", id, response.StatusCode);
            }

            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete hospital {HospitalId} via backend API.", id);
            return false;
        }
    }

    public async Task<IReadOnlyList<DepartmentDto>> GetDepartmentsAsync(CancellationToken cancellationToken = default)
    {
        if (!EnsureBaseAddress())
        {
            return Array.Empty<DepartmentDto>();
        }

        try
        {
            var departments = await _httpClient.GetFromJsonAsync<List<DepartmentDto>>(
                "api/departments",
                JsonOptions,
                cancellationToken);

            return departments ?? new List<DepartmentDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch departments from backend API.");
            return Array.Empty<DepartmentDto>();
        }
    }

    public async Task<DepartmentDto?> CreateDepartmentAsync(DepartmentCreateRequest request, CancellationToken cancellationToken = default)
    {
        if (!EnsureBaseAddress()) return null;
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/departments", request, JsonOptions, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Failed to create department. Status: {Status}", response.StatusCode);
                return null;
            }
            return await response.Content.ReadFromJsonAsync<DepartmentDto>(JsonOptions, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create department via backend API.");
            return null;
        }
    }

    public async Task<bool> UpdateDepartmentAsync(int id, DepartmentUpdateRequest request, CancellationToken cancellationToken = default)
    {
        if (!EnsureBaseAddress()) return false;
        try
        {
            var response = await _httpClient.PutAsJsonAsync($"api/departments/{id}", request, JsonOptions, cancellationToken);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update department {Id} via backend API.", id);
            return false;
        }
    }

    public async Task<bool> DeleteDepartmentAsync(int id, CancellationToken cancellationToken = default)
    {
        if (!EnsureBaseAddress()) return false;
        try
        {
            var response = await _httpClient.DeleteAsync($"api/departments/{id}", cancellationToken);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete department {Id} via backend API.", id);
            return false;
        }
    }

    public async Task<IReadOnlyList<SubDepartmentDto>> GetSubDepartmentsAsync(CancellationToken cancellationToken = default)
    {
        if (!EnsureBaseAddress())
        {
            return Array.Empty<SubDepartmentDto>();
        }

        try
        {
            var subDepartments = await _httpClient.GetFromJsonAsync<List<SubDepartmentDto>>(
                "api/subdepartments",
                JsonOptions,
                cancellationToken);

            return subDepartments ?? new List<SubDepartmentDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch sub-departments from backend API.");
            return Array.Empty<SubDepartmentDto>();
        }
    }

    public async Task<SubDepartmentDto?> CreateSubDepartmentAsync(SubDepartmentCreateRequest request, CancellationToken cancellationToken = default)
    {
        if (!EnsureBaseAddress()) return null;
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/subdepartments", request, JsonOptions, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Failed to create sub-department. Status: {Status}", response.StatusCode);
                return null;
            }
            return await response.Content.ReadFromJsonAsync<SubDepartmentDto>(JsonOptions, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create sub-department via backend API.");
            return null;
        }
    }

    public async Task<bool> UpdateSubDepartmentAsync(int id, SubDepartmentUpdateRequest request, CancellationToken cancellationToken = default)
    {
        if (!EnsureBaseAddress()) return false;
        try
        {
            var response = await _httpClient.PutAsJsonAsync($"api/subdepartments/{id}", request, JsonOptions, cancellationToken);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update sub-department {Id} via backend API.", id);
            return false;
        }
    }

    public async Task<bool> DeleteSubDepartmentAsync(int id, CancellationToken cancellationToken = default)
    {
        if (!EnsureBaseAddress()) return false;
        try
        {
            var response = await _httpClient.DeleteAsync($"api/subdepartments/{id}", cancellationToken);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete sub-department {Id} via backend API.", id);
            return false;
        }
    }

    public async Task<IReadOnlyList<CityDto>> GetCitiesAsync(CancellationToken cancellationToken = default)
    {
        if (!EnsureBaseAddress())
        {
            return Array.Empty<CityDto>();
        }

        try
        {
            var cities = await _httpClient.GetFromJsonAsync<List<CityDto>>(
                "api/cities",
                JsonOptions,
                cancellationToken);

            return cities ?? new List<CityDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch cities from backend API.");
            return Array.Empty<CityDto>();
        }
    }

    public async Task<CityDto?> CreateCityAsync(CityCreateRequest request, CancellationToken cancellationToken = default)
    {
        if (!EnsureBaseAddress()) return null;
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/cities", request, JsonOptions, cancellationToken);
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<CityDto>(JsonOptions, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create city.");
            return null;
        }
    }

    public async Task<bool> UpdateCityAsync(int id, CityUpdateRequest request, CancellationToken cancellationToken = default)
    {
        if (!EnsureBaseAddress()) return false;
        try
        {
            var response = await _httpClient.PutAsJsonAsync($"api/cities/{id}", request, JsonOptions, cancellationToken);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update city {Id}.", id);
            return false;
        }
    }

    public async Task<bool> DeleteCityAsync(int id, CancellationToken cancellationToken = default)
    {
        if (!EnsureBaseAddress()) return false;
        try
        {
            var response = await _httpClient.DeleteAsync($"api/cities/{id}", cancellationToken);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete city {Id}.", id);
            return false;
        }
    }

    public async Task<IReadOnlyList<DistrictDto>> GetDistrictsAsync(CancellationToken cancellationToken = default)
    {
        if (!EnsureBaseAddress())
        {
            return Array.Empty<DistrictDto>();
        }

        try
        {
            var districts = await _httpClient.GetFromJsonAsync<List<DistrictDto>>(
                "api/districts",
                JsonOptions,
                cancellationToken);

            return districts ?? new List<DistrictDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch districts from backend API.");
            return Array.Empty<DistrictDto>();
        }
    }

    public async Task<DistrictDto?> CreateDistrictAsync(DistrictCreateRequest request, CancellationToken cancellationToken = default)
    {
        if (!EnsureBaseAddress()) return null;
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/districts", request, JsonOptions, cancellationToken);
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<DistrictDto>(JsonOptions, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create district.");
            return null;
        }
    }

    public async Task<bool> UpdateDistrictAsync(int id, DistrictUpdateRequest request, CancellationToken cancellationToken = default)
    {
        if (!EnsureBaseAddress()) return false;
        try
        {
            var response = await _httpClient.PutAsJsonAsync($"api/districts/{id}", request, JsonOptions, cancellationToken);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update district {Id}.", id);
            return false;
        }
    }

    public async Task<bool> DeleteDistrictAsync(int id, CancellationToken cancellationToken = default)
    {
        if (!EnsureBaseAddress()) return false;
        try
        {
            var response = await _httpClient.DeleteAsync($"api/districts/{id}", cancellationToken);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete district {Id}.", id);
            return false;
        }
    }

    public async Task<IReadOnlyList<OccupancyRecordDto>> GetOccupanciesAsync(CancellationToken cancellationToken = default)
    {
        if (!EnsureBaseAddress())
        {
            return Array.Empty<OccupancyRecordDto>();
        }

        try
        {
            var occupancies = await _httpClient.GetFromJsonAsync<List<OccupancyRecordDto>>(
                "api/occupancies",
                JsonOptions,
                cancellationToken);

            return occupancies ?? new List<OccupancyRecordDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch occupancies from backend API.");
            return Array.Empty<OccupancyRecordDto>();
        }
    }

    public async Task<bool> UpdateOccupancyAsync(
        int hospitalId,
        int subDepartmentId,
        int? totalBeds,
        int? occupiedBeds,
        double? occupancyRate = null,
        CancellationToken cancellationToken = default)
    {
        if (!EnsureBaseAddress())
        {
            return false;
        }

        var request = new OccupancyUpdateRequest
        {
            OccupancyRate = occupancyRate,
            TotalBeds = totalBeds,
            OccupiedBeds = occupiedBeds
        };

        try
        {
            var response = await _httpClient.PutAsJsonAsync(
                $"api/occupancies/{hospitalId}/{subDepartmentId}",
                request,
                JsonOptions,
                cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Failed to update occupancy for hospital {HospitalId}, sub {SubDepartmentId}. Status: {Status}",
                    hospitalId,
                    subDepartmentId,
                    response.StatusCode);
            }

            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update occupancy via backend API.");
            return false;
        }
    }
}
