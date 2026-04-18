using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace FoodConnect.Infrastructure.Data;

public class FoodConnectDbContextFactory : IDesignTimeDbContextFactory<FoodConnectDbContext>
{
    public FoodConnectDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<FoodConnectDbContext>();
        var connectionString = "Server=DESKTOP-SJA6685\\SQLEXPRESS;Database=FoodConnectDB;Trusted_Connection=True;TrustServerCertificate=True;";
        optionsBuilder.UseSqlServer(connectionString);

        return new FoodConnectDbContext(optionsBuilder.Options);
    }
}

