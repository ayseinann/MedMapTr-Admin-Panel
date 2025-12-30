using medmaptr_admin.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var backendBaseUrl =
    builder.Configuration.GetValue<string>("Backend:BaseUrl")
    ?? Environment.GetEnvironmentVariable("BACKEND_BASE_URL");

if (string.IsNullOrWhiteSpace(backendBaseUrl))
{
    throw new InvalidOperationException("Backend BaseUrl is not configured. Set Backend:BaseUrl or BACKEND_BASE_URL.");
}

builder.Services.AddHttpClient<medmaptr_admin.Services.BackendApiClient>(client =>
{
    client.BaseAddress = new Uri(backendBaseUrl);
});

builder.Services.AddScoped<IDepartmentAdminService, DepartmentAdminService>();
builder.Services.AddScoped<IHospitalAdminService, HospitalAdminService>();
builder.Services.AddScoped<IOccupancyAdminService, OccupancyAdminService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dashboard}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
