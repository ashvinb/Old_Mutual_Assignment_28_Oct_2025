namespace CountryExplorer.BlazorApp.Models;

public class CountryDto
{
    public string Name { get; set; } = string.Empty;
    public string Flag { get; set; } = string.Empty;
}

public class CountryDetailsDto
{
    public string Name { get; set; } = string.Empty;
    public long Population { get; set; }
    public string Capital { get; set; } = string.Empty;
    public string Flag { get; set; } = string.Empty;
}
