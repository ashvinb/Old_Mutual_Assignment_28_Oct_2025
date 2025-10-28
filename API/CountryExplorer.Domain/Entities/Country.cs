namespace CountryExplorer.Domain.Entities;

public class Country
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string FlagUrl { get; set; } = string.Empty;
    public long Population { get; set; }
    public string Capital { get; set; } = string.Empty;
    public DateTime LastUpdated { get; set; }
}
