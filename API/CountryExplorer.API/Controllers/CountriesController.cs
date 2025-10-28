using CountryExplorer.Application.DTOs;
using CountryExplorer.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CountryExplorer.API.Controllers;

[ApiController]
[Route("[controller]")]
[Produces("application/json")]
public class CountriesController : ControllerBase
{
    private readonly ICountryService _countryService;
    private readonly ILogger<CountriesController> _logger;

    public CountriesController(
        ICountryService countryService,
        ILogger<CountriesController> logger)
    {
        _countryService = countryService;
        _logger = logger;
    }

    /// <summary>
    /// Retrieve all countries
    /// </summary>
    /// <returns>A list of countries</returns>
    /// <response code="200">Returns a list of countries</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<CountryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<CountryDto>>> GetAllCountries()
    {
        try
        {
            var countries = await _countryService.GetAllCountriesAsync();
            return Ok(countries);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all countries");
            return StatusCode(500, "An error occurred while retrieving countries");
        }
    }

    /// <summary>
    /// Retrieve details about a specific country
    /// </summary>
    /// <param name="name">The name of the country</param>
    /// <returns>Details about the country</returns>
    /// <response code="200">Returns country details</response>
    /// <response code="404">Country not found</response>
    [HttpGet("{name}")]
    [ProducesResponseType(typeof(CountryDetailsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<CountryDetailsDto>> GetCountryByName(string name)
    {
        try
        {
            var country = await _countryService.GetCountryByNameAsync(name);
            
            if (country == null)
            {
                return NotFound($"Country '{name}' not found");
            }

            return Ok(country);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving country by name: {CountryName}", name);
            return StatusCode(500, "An error occurred while retrieving the country");
        }
    }
}
