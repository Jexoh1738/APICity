using System.Text.Json.Serialization;

namespace APICity.Models;

// One category card on the home page (Maps, Weather, ...)
public class Category
{
    [JsonPropertyName("slug")] public string Slug { get; set; } = "";
    [JsonPropertyName("name")] public string Name { get; set; } = "";
    [JsonPropertyName("description")] public string? Description { get; set; }
    [JsonPropertyName("sort_order")] public int SortOrder { get; set; }
}

// One API in the catalogue
public class ApiItem
{
    [JsonPropertyName("id")] public long Id { get; set; }
    [JsonPropertyName("name")] public string Name { get; set; } = "";
    [JsonPropertyName("category_slug")] public string CategorySlug { get; set; } = "";
    [JsonPropertyName("description")] public string? Description { get; set; }
    [JsonPropertyName("url")] public string Url { get; set; } = "";
    [JsonPropertyName("license")] public string? License { get; set; }
    [JsonPropertyName("version")] public string? Version { get; set; }
    [JsonPropertyName("last_checked")] public DateOnly? LastChecked { get; set; }
    [JsonPropertyName("access")] public string? Access { get; set; }   // public | both | self-host
}
