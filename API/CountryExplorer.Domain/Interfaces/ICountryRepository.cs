using CountryExplorer.Domain.Entities;

namespace CountryExplorer.Domain.Interfaces;

public interface ICountryRepository
{
    Task<IEnumerable<Country>> GetAllCountriesAsync();
    Task<Country?> GetCountryByNameAsync(string name);
    Task AddCountriesAsync(IEnumerable<Country> countries);
    Task<bool> AnyCountriesExistAsync();
    Task<DateTime?> GetLastUpdateTimeAsync();
}
