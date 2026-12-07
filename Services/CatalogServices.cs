using System.Net.Http.Json;
using APICity.Models;

namespace APICity.Services;

// The pages only talk to this. They don't care where the data comes from.
public interface ICatalogService
{
    Task<List<Category>> GetCategoriesAsync();
    Task<Category?> GetCategoryAsync(string slug);
    Task<List<ApiItem>> GetApisAsync(string? categorySlug = null);
    Task<List<ApiItem>> SearchAsync(string query);
}

// Shared search rule: every word typed must appear somewhere in the API's info.
public static class CatalogFilter
{
    public static List<ApiItem> Search(IEnumerable<ApiItem> apis, string? query)
    {
        if (string.IsNullOrWhiteSpace(query)) return new List<ApiItem>();

        var words = query.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        return apis
            .Where(a =>
            {
                var text = $"{a.Name} {a.Description} {a.CategorySlug} {a.License}";
                return words.All(w => text.Contains(w, StringComparison.OrdinalIgnoreCase));
            })
            .OrderBy(a => a.Name)
            .ToList();
    }
}

// Filters used by the search and category pages. Every filter is optional.
public static class ApiFilters
{
    public static List<ApiItem> Apply(IEnumerable<ApiItem> apis, string? query = null,
        string? access = null, string? license = null, string? category = null)
    {
        var words = (query ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        return apis
            .Where(a => string.IsNullOrWhiteSpace(access) || a.Access == access)
            .Where(a => string.IsNullOrWhiteSpace(license) || string.Equals(a.License, license, StringComparison.OrdinalIgnoreCase))
            .Where(a => string.IsNullOrWhiteSpace(category) || a.CategorySlug == category)
            .Where(a =>
            {
                var text = $"{a.Name} {a.Description} {a.CategorySlug} {a.License}";
                return words.All(w => text.Contains(w, StringComparison.OrdinalIgnoreCase));
            })
            .OrderBy(a => a.Name)
            .ToList();
    }

    public static List<string> Licenses(IEnumerable<ApiItem> apis) =>
        apis.Select(a => a.License).Where(l => !string.IsNullOrWhiteSpace(l))
            .Select(l => l!).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(l => l).ToList();
}

// ---------------------------------------------------------------
// 1) SUPABASE version: reads the real data from your database.
// ---------------------------------------------------------------
public class SupabaseCatalogService : ICatalogService
{
    private readonly HttpClient _http;

    public SupabaseCatalogService(HttpClient http) => _http = http;

    public async Task<List<Category>> GetCategoriesAsync() =>
        await _http.GetFromJsonAsync<List<Category>>("categories?select=*&order=sort_order.asc")
        ?? new List<Category>();

    public async Task<Category?> GetCategoryAsync(string slug) =>
        (await GetCategoriesAsync()).FirstOrDefault(c => c.Slug == slug);

    public async Task<List<ApiItem>> GetApisAsync(string? categorySlug = null)
    {
        var url = "apis?select=*&order=name.asc";
        if (!string.IsNullOrWhiteSpace(categorySlug))
            url += $"&category_slug=eq.{Uri.EscapeDataString(categorySlug)}";

        return await _http.GetFromJsonAsync<List<ApiItem>>(url) ?? new List<ApiItem>();
    }

    public async Task<List<ApiItem>> SearchAsync(string query) =>
        CatalogFilter.Search(await GetApisAsync(), query);
}

// ---------------------------------------------------------------
// 2) SAMPLE version: fake data so the UI works before Supabase is set up.
//    All entries are placeholders, NOT real catalogue entries.
// ---------------------------------------------------------------
public class SampleCatalogService : ICatalogService
{
    private static readonly List<Category> Categories = new()
    {
        new() { Slug = "maps",    Name = "Maps",            Description = "Geocoding, routing and map tiles.",        SortOrder = 1 },
        new() { Slug = "weather", Name = "Weather",         Description = "Forecasts, history and climate data.",     SortOrder = 2 },
        new() { Slug = "finance", Name = "Finance",         Description = "Exchange rates, markets and economics.",   SortOrder = 3 },
        new() { Slug = "data",    Name = "Data Analysis",   Description = "Datasets, statistics and processing.",     SortOrder = 4 },
        new() { Slug = "science", Name = "Science & Space", Description = "Astronomy, research and open science.",     SortOrder = 5 },
        new() { Slug = "news",    Name = "Language & News", Description = "Translation, text tools and open news.",   SortOrder = 6 },
    };

    private static readonly List<ApiItem> Apis = Categories
        .SelectMany(c => Enumerable.Range(1, 10).Select(i => new ApiItem
        {
            Id = c.SortOrder * 100 + i,
            Name = $"Sample {c.Name} API {i}",
            CategorySlug = c.Slug,
            Description = $"Placeholder entry #{i} for the {c.Name} category. Replace with a real, verified API.",
            Url = "https://example.com",
            License = "MIT",
            Version = "v1.0",
            LastChecked = new DateOnly(2026, 11, 30)
        }))
        .ToList();

    public Task<List<Category>> GetCategoriesAsync() => Task.FromResult(Categories);

    public Task<Category?> GetCategoryAsync(string slug) =>
        Task.FromResult(Categories.FirstOrDefault(c => c.Slug == slug));

    public Task<List<ApiItem>> GetApisAsync(string? categorySlug = null) =>
        Task.FromResult(string.IsNullOrWhiteSpace(categorySlug)
            ? Apis
            : Apis.Where(a => a.CategorySlug == categorySlug).ToList());

    public Task<List<ApiItem>> SearchAsync(string query) =>
        Task.FromResult(CatalogFilter.Search(Apis, query));
}
