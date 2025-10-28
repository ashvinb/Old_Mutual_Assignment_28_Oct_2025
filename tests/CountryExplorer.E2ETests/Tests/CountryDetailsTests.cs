using CountryExplorer.E2ETests.PageObjects;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using System.Text.RegularExpressions;

namespace CountryExplorer.E2ETests.Tests;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
public class CountryDetailsTests : PageTest
{
    private CountryDetailsPage _countryDetailsPage = null!;
    private const string BaseUrl = "https://localhost:7134";

    public override BrowserNewContextOptions ContextOptions()
    {
        return new BrowserNewContextOptions
        {
            IgnoreHTTPSErrors = true // For local development with self-signed certs
        };
    }

    [SetUp]
    public void Setup()
    {
        _countryDetailsPage = new CountryDetailsPage(Page);
    }

    [Test]
    public async Task ShouldDisplayCountryName()
    {
        // Arrange
        const string countryName = "South Africa";

        // Act
        await _countryDetailsPage.NavigateToCountryAsync(countryName, BaseUrl);
        var displayedName = await _countryDetailsPage.GetCountryNameAsync();

        // Assert
        Assert.That(displayedName, Does.Contain(countryName), 
            $"Country name should contain '{countryName}'");
    }

    [Test]
    public async Task ShouldDisplayAllCountryInformation()
    {
        // Arrange
        const string countryName = "South Africa";

        // Act
        await _countryDetailsPage.NavigateToCountryAsync(countryName, BaseUrl);

        // Assert
        Assert.Multiple(async () =>
        {
            Assert.That(await _countryDetailsPage.IsPopulationDisplayedAsync(), Is.True, 
                "Population should be displayed");
            Assert.That(await _countryDetailsPage.IsCapitalDisplayedAsync(), Is.True, 
                "Capital should be displayed");
            Assert.That(await _countryDetailsPage.IsFlagImageVisibleAsync(), Is.True, 
                "Flag image should be visible");
            Assert.That(await _countryDetailsPage.IsBackButtonVisibleAsync(), Is.True, 
                "Back button should be visible");
        });
    }

    [Test]
    public async Task ShouldDisplayCorrectPopulation()
    {
        // Arrange
        const string countryName = "South Africa";

        // Act
        await _countryDetailsPage.NavigateToCountryAsync(countryName, BaseUrl);
        var population = await _countryDetailsPage.GetPopulationAsync();

        // Assert
        Assert.That(population, Is.Not.Null.And.Not.Empty, 
            "Population value should be displayed");
        Assert.That(population, Does.Contain("60,000,000"), 
            "Should display South Africa's population");
    }

    [Test]
    public async Task ShouldDisplayCorrectCapital()
    {
        // Arrange
        const string countryName = "South Africa";

        // Act
        await _countryDetailsPage.NavigateToCountryAsync(countryName, BaseUrl);
        var capital = await _countryDetailsPage.GetCapitalAsync();

        // Assert
        Assert.That(capital, Is.Not.Null.And.Not.Empty, 
            "Capital value should be displayed");
        Assert.That(capital, Does.Contain("Pretoria"), 
            "Should display South Africa's capital");
    }

    [Test]
    public async Task ShouldNavigateBackToList()
    {
        // Arrange
        const string countryName = "South Africa";
        await _countryDetailsPage.NavigateToCountryAsync(countryName, BaseUrl);

        // Act
        await _countryDetailsPage.ClickBackButtonAsync();

        // Assert
        await Expect(Page).ToHaveURLAsync(BaseUrl);
        await Expect(Page).ToHaveTitleAsync(new Regex("Country Explorer"));
    }

    [Test]
    [TestCase("United States")]
    [TestCase("United Kingdom")]
    [TestCase("France")]
    [TestCase("Germany")]
    [TestCase("Canada")]
    public async Task ShouldDisplayDetailsForMultipleCountries(string countryName)
    {
        // Act
        await _countryDetailsPage.NavigateToCountryAsync(countryName, BaseUrl);
        var displayedName = await _countryDetailsPage.GetCountryNameAsync();

        // Assert
        Assert.That(displayedName, Does.Contain(countryName), 
            $"Should display details for {countryName}");
        
        Assert.Multiple(async () =>
        {
            Assert.That(await _countryDetailsPage.IsPopulationDisplayedAsync(), Is.True);
            Assert.That(await _countryDetailsPage.IsCapitalDisplayedAsync(), Is.True);
            Assert.That(await _countryDetailsPage.IsFlagImageVisibleAsync(), Is.True);
        });
    }

    [Test]
    public async Task ShouldHaveCorrectPageTitle()
    {
        // Arrange
        const string countryName = "South Africa";

        // Act
        await _countryDetailsPage.NavigateToCountryAsync(countryName, BaseUrl);

        // Assert
        await Expect(Page).ToHaveTitleAsync(new Regex($"{countryName} - Country Explorer"));
    }

    [Test]
    public async Task ShouldHaveCorrectUrl()
    {
        // Arrange
        const string countryName = "South Africa";

        // Act
        await _countryDetailsPage.NavigateToCountryAsync(countryName, BaseUrl);
        var url = await _countryDetailsPage.GetPageUrlAsync();

        // Assert
        Assert.That(url, Does.Contain("/country/South%20Africa"), 
            "URL should contain the country name");
    }

    [Test]
    public async Task ShouldDisplayFlagImage()
    {
        // Arrange
        const string countryName = "Japan";

        // Act
        await _countryDetailsPage.NavigateToCountryAsync(countryName, BaseUrl);
        
        // Assert
        var flagImage = Page.Locator($"img[alt='{countryName} flag']");
        await Expect(flagImage).ToBeVisibleAsync();
    }

    [Test]
    public async Task ShouldNavigateFromListToDetailsAndBack()
    {
        // Arrange - Start at home page
        var listPage = new CountryListPage(Page, BaseUrl);
        await listPage.NavigateAsync();

        // Act - Navigate to details
        await listPage.ClickCountryCardAsync("Brazil");
        await Expect(Page).ToHaveURLAsync(new Regex(@"/country/Brazil"));

        // Assert - Verify details page
        var countryName = await _countryDetailsPage.GetCountryNameAsync();
        Assert.That(countryName, Does.Contain("Brazil"));

        // Act - Navigate back
        await _countryDetailsPage.ClickBackButtonAsync();

        // Assert - Verify back on list page
        await Expect(Page).ToHaveURLAsync(BaseUrl);
        var heading = await listPage.GetPageHeadingAsync();
        Assert.That(heading, Does.Contain("Country Explorer"));
    }
}
