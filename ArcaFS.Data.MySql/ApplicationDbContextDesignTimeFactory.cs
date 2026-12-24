using Microsoft.EntityFrameworkCore.Design;

namespace ArcaFS.Data.MySql;

/// <summary>
/// Used by <c>dotnet ef</c> so migrations can be generated without a running MySQL instance.
/// </summary>
public class ApplicationDbContextDesignTimeFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
        optionsBuilder.UseMySql(
            "Server=localhost;Database=arcafs_design;User=root;Password=design", MySqlServerVersions.Resolve(),
            mysql => mysql.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.GetName().Name));
        return new ApplicationDbContext(optionsBuilder.Options);
    }
}