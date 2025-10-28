using CountryExplorer.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CountryExplorer.Infrastructure.Data;

public class CountryDbContext : DbContext
{
    public CountryDbContext(DbContextOptions<CountryDbContext> options) : base(options)
    {
    }

    public DbSet<Country> Countries { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Country>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.FlagUrl).IsRequired().HasMaxLength(500);
            entity.Property(e => e.Capital).HasMaxLength(200);
            entity.Property(e => e.Population).IsRequired();
            entity.Property(e => e.LastUpdated).IsRequired();
            
            entity.HasIndex(e => e.Name).IsUnique();

            // Seed data - Note: IDs are explicitly set for consistency across environments
            entity.HasData(
                new Country
                {
                    Id = 1,
                    Name = "South Africa",
                    FlagUrl = "https://flagsapi.com/ZA/flat/64.png",
                    Population = 60000000,
                    Capital = "Pretoria",
                    LastUpdated = new DateTime(2025, 10, 26, 0, 0, 0, DateTimeKind.Utc)
                },
                new Country
                {
                    Id = 2,
                    Name = "United States",
                    FlagUrl = "https://flagsapi.com/US/flat/64.png",
                    Population = 331000000,
                    Capital = "Washington, D.C.",
                    LastUpdated = new DateTime(2025, 10, 26, 0, 0, 0, DateTimeKind.Utc)
                },
                new Country
                {
                    Id = 3,
                    Name = "India",
                    FlagUrl = "https://flagsapi.com/IN/flat/64.png",
                    Population = 1400000000,
                    Capital = "New Delhi",
                    LastUpdated = new DateTime(2025, 10, 26, 0, 0, 0, DateTimeKind.Utc)
                },
                new Country
                {
                    Id = 4,
                    Name = "Brazil",
                    FlagUrl = "https://flagsapi.com/BR/flat/64.png",
                    Population = 214000000,
                    Capital = "Brasília",
                    LastUpdated = new DateTime(2025, 10, 26, 0, 0, 0, DateTimeKind.Utc)
                },
                new Country
                {
                    Id = 5,
                    Name = "United Kingdom",
                    FlagUrl = "https://flagsapi.com/GB/flat/64.png",
                    Population = 67000000,
                    Capital = "London",
                    LastUpdated = new DateTime(2025, 10, 26, 0, 0, 0, DateTimeKind.Utc)
                },
                new Country
                {
                    Id = 6,
                    Name = "Germany",
                    FlagUrl = "https://flagsapi.com/DE/flat/64.png",
                    Population = 83000000,
                    Capital = "Berlin",
                    LastUpdated = new DateTime(2025, 10, 26, 0, 0, 0, DateTimeKind.Utc)
                },
                new Country
                {
                    Id = 7,
                    Name = "France",
                    FlagUrl = "https://flagsapi.com/FR/flat/64.png",
                    Population = 65000000,
                    Capital = "Paris",
                    LastUpdated = new DateTime(2025, 10, 26, 0, 0, 0, DateTimeKind.Utc)
                },
                new Country
                {
                    Id = 8,
                    Name = "Australia",
                    FlagUrl = "https://flagsapi.com/AU/flat/64.png",
                    Population = 26000000,
                    Capital = "Canberra",
                    LastUpdated = new DateTime(2025, 10, 26, 0, 0, 0, DateTimeKind.Utc)
                },
                new Country
                {
                    Id = 9,
                    Name = "Japan",
                    FlagUrl = "https://flagsapi.com/JP/flat/64.png",
                    Population = 125000000,
                    Capital = "Tokyo",
                    LastUpdated = new DateTime(2025, 10, 26, 0, 0, 0, DateTimeKind.Utc)
                },
                new Country
                {
                    Id = 10,
                    Name = "Canada",
                    FlagUrl = "https://flagsapi.com/CA/flat/64.png",
                    Population = 39000000,
                    Capital = "Ottawa",
                    LastUpdated = new DateTime(2025, 10, 26, 0, 0, 0, DateTimeKind.Utc)
                }
            );
        });
    }
}
