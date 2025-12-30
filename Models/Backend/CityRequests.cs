namespace medmaptr_admin.Models.Backend;

public class CityCreateRequest
{
    public string Name { get; set; } = string.Empty;
}

public class CityUpdateRequest : CityCreateRequest
{
}
