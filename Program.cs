using APICity.Components;
using APICity.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var sbUrl = builder.Configuration["Supabase:Url"];
var sbKey = builder.Configuration["Supabase:AnonKey"];

if (!string.IsNullOrWhiteSpace(sbUrl) && !string.IsNullOrWhiteSpace(sbKey) && !sbUrl.Contains("YOUR-"))
{
    // Real data from Supabase
    builder.Services.AddHttpClient<ICatalogService, SupabaseCatalogService>(client =>
    {
        client.BaseAddress = new Uri(sbUrl.TrimEnd('/') + "/rest/v1/");
        client.DefaultRequestHeaders.Add("apikey", sbKey);
        client.DefaultRequestHeaders.Add("Authorization", $"Bearer {sbKey}");
    });
}
else
{
    // Fake sample data so the UI still works
    builder.Services.AddSingleton<ICatalogService, SampleCatalogService>();
}

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();