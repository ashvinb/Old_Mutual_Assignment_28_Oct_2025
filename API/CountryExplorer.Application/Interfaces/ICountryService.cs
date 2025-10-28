using CountryExplorer.Application.DTOs;

namespace CountryExplorer.Application.Interfaces;

public interface ICountryService
{
    Task<IEnumerable<CountryDto>> GetAllCountriesAsync();
    Task<CountryDetailsDto?> GetCountryByNameAsync(string name);
}
