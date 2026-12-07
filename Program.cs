using APICity.Components;
using APICity.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var sbUrl = builder.Configuration["Supabase:Url"];
var sbKey = builder.Configuration["Supabase:AnonKey"];
var sbConfigured = !string.IsNullOrWhiteSpace(sbUrl) && !string.IsNullOrWhiteSpace(sbKey) && !sbUrl.Contains("YOUR-");

if (sbConfigured)
{
    Console.WriteLine($"[APICity] Using SUPABASE data: {sbUrl}");
    builder.Services.AddHttpClient<ICatalogService, SupabaseCatalogService>(client =>
    {
        client.BaseAddress = new Uri(sbUrl!.TrimEnd('/') + "/rest/v1/");
        client.Timeout = TimeSpan.FromSeconds(10);
        client.DefaultRequestHeaders.Add("apikey", sbKey);
        client.DefaultRequestHeaders.Add("Authorization", $"Bearer {sbKey}");
    });
}
else if (builder.Environment.IsDevelopment())
{
    Console.WriteLine($"[APICity] Using SAMPLE data. Supabase:Url = '{sbUrl ?? "(not found)"}', environment = {builder.Environment.EnvironmentName}");
    builder.Services.AddSingleton<ICatalogService, SampleCatalogService>();
}
else
{
    throw new InvalidOperationException(
        "Supabase settings are missing. Set the environment variables Supabase__Url and Supabase__AnonKey on your host.");
}

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found");
app.UseHttpsRedirection();

// Basic safety headers on every response
app.Use(async (context, next) =>
{
    var h = context.Response.Headers;
    h["X-Content-Type-Options"] = "nosniff";
    h["Referrer-Policy"] = "strict-origin-when-cross-origin";
    h["X-Frame-Options"] = "DENY";
    await next();
});

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();