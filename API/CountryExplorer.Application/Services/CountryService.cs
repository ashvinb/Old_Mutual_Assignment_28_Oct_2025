using AutoMapper;
using CountryExplorer.Application.DTOs;
using CountryExplorer.Application.Interfaces;
using CountryExplorer.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace CountryExplorer.Application.Services;

public class CountryService : ICountryService
{
    private readonly ICountryRepository _countryRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<CountryService> _logger;

    public CountryService(
        ICountryRepository countryRepository, 
        IMapper mapper,
        ILogger<CountryService> logger)
    {
        _countryRepository = countryRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<IEnumerable<CountryDto>> GetAllCountriesAsync()
    {
        try
        {
            var countries = await _countryRepository.GetAllCountriesAsync();
            return _mapper.Map<IEnumerable<CountryDto>>(countries);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all countries");
            throw;
        }
    }

    public async Task<CountryDetailsDto?> GetCountryByNameAsync(string name)
    {
        try
        {
            var country = await _countryRepository.GetCountryByNameAsync(name);
            return country == null ? null : _mapper.Map<CountryDetailsDto>(country);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving country by name: {CountryName}", name);
            throw;
        }
    }

}
