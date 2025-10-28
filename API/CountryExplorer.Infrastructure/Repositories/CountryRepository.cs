using CountryExplorer.Domain.Entities;
using CountryExplorer.Domain.Interfaces;
using CountryExplorer.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CountryExplorer.Infrastructure.Repositories;

public class CountryRepository : ICountryRepository
{
    private readonly CountryDbContext _context;

    public CountryRepository(CountryDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Country>> GetAllCountriesAsync()
    {
        return await _context.Countries
            .OrderBy(c => c.Name)
            .ToListAsync();
    }

    public async Task<Country?> GetCountryByNameAsync(string name)
    {
        return await _context.Countries
            .FirstOrDefaultAsync(c => c.Name.ToLower() == name.ToLower());
    }

    public async Task AddCountriesAsync(IEnumerable<Country> countries)
    {
        await _context.Countries.AddRangeAsync(countries);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> AnyCountriesExistAsync()
    {
        return await _context.Countries.AnyAsync();
    }

    public async Task<DateTime?> GetLastUpdateTimeAsync()
    {
        var lastUpdate = await _context.Countries
            .OrderByDescending(c => c.LastUpdated)
            .Select(c => c.LastUpdated)
            .FirstOrDefaultAsync();

        return lastUpdate == default ? null : lastUpdate;
    }
}
