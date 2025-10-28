using CountryExplorer.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CountryExplorer.Infrastructure.Data;

public class CountryDbContextFactory : IDesignTimeDbContextFactory<CountryDbContext>
{
    public CountryDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<CountryDbContext>();
        optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=CountryExplorerDb;Trusted_Connection=True;MultipleActiveResultSets=true");

        return new CountryDbContext(optionsBuilder.Options);
    }
}
