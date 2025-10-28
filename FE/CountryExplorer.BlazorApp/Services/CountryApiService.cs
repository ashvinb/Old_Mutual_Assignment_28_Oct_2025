using CountryExplorer.BlazorApp.Models;
using System.Net.Http.Json;

namespace CountryExplorer.BlazorApp.Services;

public class CountryApiService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<CountryApiService> _logger;

    public CountryApiService(HttpClient httpClient, ILogger<CountryApiService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<List<CountryDto>> GetAllCountriesAsync()
    {
        try
        {
            var countries = await _httpClient.GetFromJsonAsync<List<CountryDto>>("Countries");
            return countries ?? new List<CountryDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching countries from API");
            return new List<CountryDto>();
        }
    }

    public async Task<CountryDetailsDto?> GetCountryByNameAsync(string name)
    {
        try
        {
            var country = await _httpClient.GetFromJsonAsync<CountryDetailsDto>($"Countries/{name}");
            return country;
        }
        catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            _logger.LogWarning("Country '{CountryName}' not found", name);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching country details for '{CountryName}'", name);
            return null;
        }
    }
}
