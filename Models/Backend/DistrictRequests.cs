namespace medmaptr_admin.Models.Backend;

public class DistrictCreateRequest
{
    public string Name { get; set; } = string.Empty;
    public int CityId { get; set; }
}

public class DistrictUpdateRequest : DistrictCreateRequest
{
}
