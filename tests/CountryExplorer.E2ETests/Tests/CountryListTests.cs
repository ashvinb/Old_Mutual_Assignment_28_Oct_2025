using CountryExplorer.E2ETests.PageObjects;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using System.Text.RegularExpressions;

namespace CountryExplorer.E2ETests.Tests;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
public class CountryListTests : PageTest
{
    private CountryListPage _countryListPage = null!;
    private const string BaseUrl = "https://localhost:7134";

    public override BrowserNewContextOptions ContextOptions()
    {
        return new BrowserNewContextOptions
        {
            IgnoreHTTPSErrors = true // For local development with self-signed certs
        };
    }

    [SetUp]
    public async Task Setup()
    {
        _countryListPage = new CountryListPage(Page, BaseUrl);
        await _countryListPage.NavigateAsync();
    }

    [Test]
    public async Task ShouldDisplayCountryExplorerHeading()
    {
        // Act
        var heading = await _countryListPage.GetPageHeadingAsync();

        // Assert
        Assert.That(heading, Does.Contain("Country Explorer"), 
            "Page should display 'Country Explorer' heading");
    }

    [Test]
    public async Task ShouldDisplayMultipleCountries()
    {
        // Act
        var countryCount = await _countryListPage.GetCountryCardCountAsync();

        // Assert
        Assert.That(countryCount, Is.GreaterThan(0), 
            "At least one country should be displayed");
        Assert.That(countryCount, Is.EqualTo(10), 
            "Should display exactly 10 countries");
    }

    [Test]
    public async Task ShouldDisplayExpectedCountries()
    {
        // Assert - Check for known countries based on the seeded data
        Assert.Multiple(async () =>
        {
            Assert.That(await _countryListPage.IsCountryDisplayedAsync("South Africa"), Is.True, 
                "South Africa should be displayed");
            Assert.That(await _countryListPage.IsCountryDisplayedAsync("United States"), Is.True, 
                "United States should be displayed");
            Assert.That(await _countryListPage.IsCountryDisplayedAsync("United Kingdom"), Is.True, 
                "United Kingdom should be displayed");
            Assert.That(await _countryListPage.IsCountryDisplayedAsync("Australia"), Is.True, 
                "Australia should be displayed");
            Assert.That(await _countryListPage.IsCountryDisplayedAsync("Canada"), Is.True, 
                "Canada should be displayed");
        });
    }

    [Test]
    public async Task ShouldDisplayCountryCards()
    {
        // Assert - Verify specific country cards are visible with flags
        Assert.Multiple(async () =>
        {
            Assert.That(await _countryListPage.IsCountryCardVisibleAsync("South Africa"), Is.True, 
                "South Africa card should be visible");
            Assert.That(await _countryListPage.IsCountryCardVisibleAsync("Brazil"), Is.True, 
                "Brazil card should be visible");
            Assert.That(await _countryListPage.IsCountryCardVisibleAsync("Japan"), Is.True, 
                "Japan card should be visible");
        });
    }

    [Test]
    public async Task ShouldNavigateToCountryDetailsWhenClicked()
    {
        // Act
        await _countryListPage.ClickCountryCardAsync("South Africa");

        // Assert
        await Expect(Page).ToHaveURLAsync(new Regex(@"/country/South%20Africa"));
        await Expect(Page).ToHaveTitleAsync(new Regex("South Africa"));
    }

    [Test]
    public async Task ShouldNavigateToFirstCountry()
    {
        // Act
        await _countryListPage.ClickFirstCountryAsync();

        // Assert
        await Expect(Page).ToHaveURLAsync(new Regex(@"/country/.+"));
    }

    [Test]
    [TestCase("United States")]
    [TestCase("United Kingdom")]
    [TestCase("France")]
    [TestCase("Germany")]
    [TestCase("India")]
    public async Task ShouldNavigateToSpecificCountry(string countryName)
    {
        // Act
        await _countryListPage.ClickCountryCardAsync(countryName);

        // Assert
        var encodedName = Uri.EscapeDataString(countryName);
        await Expect(Page).ToHaveURLAsync(new Regex($@"/country/{encodedName}"));
    }

    [Test]
    public async Task ShouldDisplayAllExpectedCountries()
    {
        // Act
        var countries = await _countryListPage.GetAllCountryNamesAsync();

        // Assert
        Assert.That(countries, Has.Count.EqualTo(10), "Should have 10 countries");
        
        var expectedCountries = new[] 
        { 
            "Australia", "Brazil", "Canada", "France", "Germany", 
            "India", "Japan", "South Africa", "United Kingdom", "United States" 
        };
        
        foreach (var expected in expectedCountries)
        {
            Assert.That(countries, Does.Contain(expected), 
                $"Country list should contain {expected}");
        }
    }

    [Test]
    public async Task ShouldHaveNavigationLink()
    {
        // Assert
        var navLink = Page.GetByRole(AriaRole.Link, new() { Name = "Countries" });
        await Expect(navLink).ToBeVisibleAsync();
    }
}
