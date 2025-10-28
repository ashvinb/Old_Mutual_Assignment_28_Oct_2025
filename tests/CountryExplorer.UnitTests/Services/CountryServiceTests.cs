using AutoMapper;
using CountryExplorer.Application.DTOs;
using CountryExplorer.Application.Services;
using CountryExplorer.Domain.Entities;
using CountryExplorer.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace CountryExplorer.UnitTests.Services;

public class CountryServiceTests
{
    private readonly Mock<ICountryRepository> _mockRepository;
    private readonly Mock<IMapper> _mockMapper;
    private readonly Mock<ILogger<CountryService>> _mockLogger;
    private readonly CountryService _service;

    public CountryServiceTests()
    {
        _mockRepository = new Mock<ICountryRepository>();
        _mockMapper = new Mock<IMapper>();
        _mockLogger = new Mock<ILogger<CountryService>>();
        _service = new CountryService(_mockRepository.Object, _mockMapper.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task GetAllCountriesAsync_ReturnsListOfCountries()
    {
        // Arrange
        var countries = new List<Country>
        {
            new Country { Id = 1, Name = "United States", FlagUrl = "https://flag.url", Population = 331000000, Capital = "Washington, D.C." },
            new Country { Id = 2, Name = "Canada", FlagUrl = "https://flag.url", Population = 38000000, Capital = "Ottawa" }
        };

        var countryDtos = new List<CountryDto>
        {
            new CountryDto { Name = "United States", Flag = "https://flag.url" },
            new CountryDto { Name = "Canada", Flag = "https://flag.url" }
        };

        _mockRepository.Setup(r => r.GetAllCountriesAsync()).ReturnsAsync(countries);
        _mockMapper.Setup(m => m.Map<IEnumerable<CountryDto>>(countries)).Returns(countryDtos);

        // Act
        var result = await _service.GetAllCountriesAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count());
        _mockRepository.Verify(r => r.GetAllCountriesAsync(), Times.Once);
    }

    [Fact]
    public async Task GetCountryByNameAsync_ReturnsCountryDetails()
    {
        // Arrange
        var country = new Country 
        { 
            Id = 1, 
            Name = "United States", 
            FlagUrl = "https://flag.url", 
            Population = 331000000, 
            Capital = "Washington, D.C." 
        };

        var countryDetailsDto = new CountryDetailsDto 
        { 
            Name = "United States", 
            Flag = "https://flag.url", 
            Population = 331000000, 
            Capital = "Washington, D.C." 
        };

        _mockRepository.Setup(r => r.GetCountryByNameAsync("United States")).ReturnsAsync(country);
        _mockMapper.Setup(m => m.Map<CountryDetailsDto>(country)).Returns(countryDetailsDto);

        // Act
        var result = await _service.GetCountryByNameAsync("United States");

        // Assert
        Assert.NotNull(result);
        Assert.Equal("United States", result.Name);
        Assert.Equal(331000000, result.Population);
        _mockRepository.Verify(r => r.GetCountryByNameAsync("United States"), Times.Once);
    }

    [Fact]
    public async Task GetCountryByNameAsync_ReturnsNull_WhenCountryNotFound()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetCountryByNameAsync("NonExistent")).ReturnsAsync((Country?)null);

        // Act
        var result = await _service.GetCountryByNameAsync("NonExistent");

        // Assert
        Assert.Null(result);
        _mockRepository.Verify(r => r.GetCountryByNameAsync("NonExistent"), Times.Once);
    }
}
