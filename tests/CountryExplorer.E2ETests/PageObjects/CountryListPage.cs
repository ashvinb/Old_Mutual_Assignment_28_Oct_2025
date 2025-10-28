using Microsoft.Playwright;

namespace CountryExplorer.E2ETests.PageObjects;

public class CountryListPage
{
    private readonly IPage _page;
    private readonly string _baseUrl;

    public CountryListPage(IPage page, string baseUrl = "https://localhost:7134")
    {
        _page = page;
        _baseUrl = baseUrl;
    }

    // Locators based on actual HTML structure
    private ILocator PageHeading => _page.GetByRole(AriaRole.Heading, new() { Name = "Country Explorer", Level = 1 });
    private ILocator CountryCards => _page.Locator(".country-card");
    private ILocator NavLink => _page.GetByRole(AriaRole.Link, new() { Name = "Countries" });

    // Actions
    public async Task NavigateAsync()
    {
        await _page.GotoAsync(_baseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        
        // Wait for Blazor to initialize and country cards to load
        await _page.WaitForSelectorAsync(".country-card", new() { Timeout = 10000 });
    }

    public async Task ClickCountryCardAsync(string countryName)
    {
        // Use more specific locator - find the country-card that contains the country name
        var card = _page.Locator(".country-card").Filter(new() { HasText = countryName });
        await card.ClickAsync();
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    public async Task ClickFirstCountryAsync()
    {
        await CountryCards.First.ClickAsync();
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    // Assertions
    public async Task<int> GetCountryCardCountAsync()
    {
        return await CountryCards.CountAsync();
    }

    public async Task<string?> GetPageHeadingAsync()
    {
        return await PageHeading.TextContentAsync();
    }

    public async Task<bool> IsCountryDisplayedAsync(string countryName)
    {
        return await _page.Locator($"text={countryName}").IsVisibleAsync();
    }

    public async Task<bool> IsCountryCardVisibleAsync(string countryName)
    {
        var card = _page.Locator(".country-card").Filter(new() { HasText = countryName });
        return await card.First.IsVisibleAsync();
    }

    public async Task<List<string>> GetAllCountryNamesAsync()
    {
        var names = new List<string>();
        var count = await CountryCards.CountAsync();
        
        for (int i = 0; i < count; i++)
        {
            var card = CountryCards.Nth(i);
            var text = await card.TextContentAsync();
            if (!string.IsNullOrWhiteSpace(text))
            {
                names.Add(text.Trim());
            }
        }
        
        return names;
    }
}
