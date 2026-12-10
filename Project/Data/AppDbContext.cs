using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Project.Entities;

namespace Project.Data;

public class AppDbContext : DbContext
{
    public DbSet<QuoteEntity> Quotes {get; set;}
    public AppDbContext() { }
    // parameterized is used for tests
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // if using parameterized constructor above(tests). returns true and code below is skipped
        if (!optionsBuilder.IsConfigured)
        {
            var config = new ConfigurationBuilder()
                .AddUserSecrets<AppDbContext>()
                .Build();

            var connectionString = config.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not found in user secrets.");

            optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
        }
    }

}