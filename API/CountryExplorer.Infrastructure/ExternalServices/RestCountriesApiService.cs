using CountryExplorer.Domain.Entities;
using CountryExplorer.Domain.Interfaces;
using CountryExplorer.Infrastructure.ExternalServices.Models;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace CountryExplorer.Infrastructure.ExternalServices;

public class RestCountriesApiService
{
    private readonly HttpClient _httpClient;
    private readonly ICountryRepository _countryRepository;
    private readonly ILogger<RestCountriesApiService> _logger;
    private const string ApiUrl = "https://restcountries.com/v3.1/all";

    public RestCountriesApiService(
        HttpClient httpClient, 
        ICountryRepository countryRepository,
        ILogger<RestCountriesApiService> logger)
    {
        _httpClient = httpClient;
        _countryRepository = countryRepository;
        _logger = logger;
    }

    public async Task<List<Country>> FetchCountriesAsync()
    {
        try
        {
            _logger.LogInformation("Fetching countries from REST Countries API");
            
            var response = await _httpClient.GetAsync(ApiUrl);
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var restCountries = JsonSerializer.Deserialize<List<RestCountryResponse>>(content);

            if (restCountries == null || !restCountries.Any())
            {
                _logger.LogWarning("No countries returned from API");
                return new List<Country>();
            }

            var countries = restCountries.Select(rc => new Country
            {
                Name = rc.Name?.Common ?? "Unknown",
                Population = rc.Population,
                Capital = rc.Capital?.FirstOrDefault() ?? "N/A",
                FlagUrl = rc.Flags?.Png ?? rc.Flags?.Svg ?? string.Empty,
                LastUpdated = DateTime.UtcNow
            }).ToList();

            _logger.LogInformation("Successfully fetched {Count} countries", countries.Count);
            return countries;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error while fetching countries from REST Countries API");
            throw;
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "JSON deserialization error while processing countries");
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error while fetching countries");
            throw;
        }
    }

    public async Task InitializeCountriesInDatabaseAsync()
    {
        try
        {
            var hasCountries = await _countryRepository.AnyCountriesExistAsync();
            
            if (hasCountries)
            {
                _logger.LogInformation("Countries already exist in database. Skipping initialization.");
                return;
            }

            _logger.LogInformation("Database is empty. Initializing countries from REST Countries API");
            
            var countries = await FetchCountriesAsync();
            
            if (countries.Any())
            {
                await _countryRepository.AddCountriesAsync(countries);
                _logger.LogInformation("Successfully initialized {Count} countries in database", countries.Count);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error initializing countries in database");
            throw;
        }
    }
}
