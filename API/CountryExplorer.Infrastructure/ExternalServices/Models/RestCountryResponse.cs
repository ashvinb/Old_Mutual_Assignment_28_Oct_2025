using System.Text.Json.Serialization;

namespace CountryExplorer.Infrastructure.ExternalServices.Models;

public class RestCountryResponse
{
    [JsonPropertyName("name")]
    public NameInfo? Name { get; set; }

    [JsonPropertyName("population")]
    public long Population { get; set; }

    [JsonPropertyName("capital")]
    public List<string>? Capital { get; set; }

    [JsonPropertyName("flags")]
    public FlagInfo? Flags { get; set; }
}

public class NameInfo
{
    [JsonPropertyName("common")]
    public string Common { get; set; } = string.Empty;

    [JsonPropertyName("official")]
    public string Official { get; set; } = string.Empty;
}

public class FlagInfo
{
    [JsonPropertyName("png")]
    public string Png { get; set; } = string.Empty;

    [JsonPropertyName("svg")]
    public string Svg { get; set; } = string.Empty;
}
