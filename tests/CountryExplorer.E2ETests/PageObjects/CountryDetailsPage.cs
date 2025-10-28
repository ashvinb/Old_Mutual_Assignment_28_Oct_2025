using Microsoft.Playwright;

namespace CountryExplorer.E2ETests.PageObjects;

public class CountryDetailsPage
{
    private readonly IPage _page;

    public CountryDetailsPage(IPage page)
    {
        _page = page;
    }

    // Locators based on actual HTML structure
    private ILocator CountryHeading => _page.GetByRole(AriaRole.Heading, new() { Level = 1 });
    private ILocator PopulationLabel => _page.Locator("strong:has-text('Population:')");
    private ILocator PopulationValue => _page.Locator("text=/Population:\\s*([\\d,]+)/");
    private ILocator CapitalLabel => _page.Locator("strong:has-text('Capital:')");
    private ILocator CapitalValue => _page.Locator("text=/Capital:\\s*(\\w+)/");
    private ILocator FlagImage => _page.Locator("img[alt*='flag']");
    private ILocator BackButton => _page.GetByRole(AriaRole.Button, new() { Name = "← Back to All Countries" });

    // Actions
    public async Task NavigateToCountryAsync(string countryName, string baseUrl = "https://localhost:7134")
    {
        var encodedName = Uri.EscapeDataString(countryName);
        await _page.GotoAsync($"{baseUrl}/country/{encodedName}");
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        
        // Wait for country details to load
        await _page.WaitForSelectorAsync("h1");
    }

    public async Task ClickBackButtonAsync()
    {
        await BackButton.ClickAsync();
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    // Assertions
    public async Task<string?> GetCountryNameAsync()
    {
        return await CountryHeading.TextContentAsync();
    }

    public async Task<bool> IsPopulationDisplayedAsync()
    {
        return await PopulationLabel.IsVisibleAsync();
    }

    public async Task<bool> IsCapitalDisplayedAsync()
    {
        return await CapitalLabel.IsVisibleAsync();
    }

    public async Task<bool> IsFlagImageVisibleAsync()
    {
        return await FlagImage.IsVisibleAsync();
    }

    public async Task<string?> GetPopulationAsync()
    {
        // Get the parent div containing both label and value
        var populationSection = _page.Locator("strong:has-text('Population:')").Locator("..");
        var text = await populationSection.TextContentAsync();
        return text?.Replace("Population:", "").Trim();
    }

    public async Task<string?> GetCapitalAsync()
    {
        // Get the parent div containing both label and value
        var capitalSection = _page.Locator("strong:has-text('Capital:')").Locator("..");
        var text = await capitalSection.TextContentAsync();
        return text?.Replace("Capital:", "").Trim();
    }

    public async Task<bool> IsBackButtonVisibleAsync()
    {
        return await BackButton.IsVisibleAsync();
    }

    public async Task<string> GetPageUrlAsync()
    {
        return _page.Url;
    }
}
