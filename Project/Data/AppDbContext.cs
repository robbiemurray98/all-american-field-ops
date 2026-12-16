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

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<QuoteEntity>(entity =>
        {
            entity.ToTable("quotes");

            entity.HasKey(q => q.Id);

            entity.Property(q => q.CalculatedTotal).HasPrecision(10, 2);

            entity.Property(q => q.SquareFootage)
                .HasMaxLength(100)
                .HasPrecision(10, 2);

            // restricts deletion of parent quote if children exist
            entity.HasOne(q => q.Customer)
                .WithMany(c => c.Quotes)
                .HasForeignKey(q => q.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(q => q.Location)
                .WithMany()
                .HasForeignKey(q => q.ServiceLocationId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<CustomerEntity>(entity =>
        {
            entity.ToTable("customers");

            entity.HasKey(c => c.Id);

        });

        modelBuilder.Entity<JobEntity>(entity =>
        {
            entity.ToTable("jobs");

            entity.HasKey(j => j.Id);

            entity.Property(j => j.JobNotes)
                .HasMaxLength(200);

            // restricts deletion of parent job if children exist
            entity.HasOne(j => j.Customer)
                .WithMany(c => c.Jobs)
                .HasForeignKey(j => j.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(j => j.Location)
                .WithMany()
                .HasForeignKey(j => j.ServiceLocationId)
                .OnDelete(DeleteBehavior.Restrict);

            // prevents deleting any quote that has been converted into a job
            entity.HasOne(j => j.Quote)
                .WithMany()
                .HasForeignKey(j => j.QuoteId)
                .OnDelete(DeleteBehavior.Restrict);
                
        });

        modelBuilder.Entity<JobAssignmentEntity>(entity =>
        {
            entity.ToTable("job assignments");

            entity.HasKey(ja => ja.Id);

            // prevents adding a crew member to one job twice
            entity.HasIndex(ja => new {ja.JobId, ja.CrewMemberId})
            .IsUnique();

            // removes crew assignments if a job is deleted
            entity.HasOne(ja => ja.Job)
                .WithMany(j => j.Assignments)
                .HasForeignKey(ja => ja.JobId)
                .OnDelete(DeleteBehavior.Cascade);

            // prevents deleting a crew member if they have been assigned to a job
            entity.HasOne(ja => ja.CrewMember)
                .WithMany(cm => cm.Assignments)
                .HasForeignKey(ja => ja.CrewMemberId)
                .OnDelete(DeleteBehavior.Restrict);
              
        });

        modelBuilder.Entity<CrewMemberEntity>(entity =>
        {
            entity.ToTable("crew members");

            entity.HasKey(cm => cm.Id);

        });

        modelBuilder.Entity<ServiceLocationEntity>(entity =>
        {
            entity.ToTable("service locations");

            entity.HasKey(sl => sl.Id);

            // prevents deletion of customer if service location is a child
            entity.HasOne(sl => sl.Customer)
                .WithMany(c => c.ServiceLocations)
                .HasForeignKey(sl => sl.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<JobLineItemEntity>(entity =>
        {
            entity.ToTable("job line items");

            entity.HasKey(jl => jl.Id);

            // cascades deletion of a job that a service item is connected to 
            entity.HasOne(jl => jl.Job)
                .WithMany(j => j.JobLineItems)
                .HasForeignKey(jl => jl.JobId)
                .OnDelete(DeleteBehavior.Cascade);

            // restricts deletion of a service item if it is attached to a job
            entity.HasOne(jl => jl.ServiceItem)
                .WithMany()
                .HasForeignKey(jl => jl.ServiceItemId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<QuoteLineItemEntity>(entity =>
        {
            entity.ToTable("quote line items");

            entity.HasKey(ql => ql.Id);

            // cascades deletion of reference to service item if quote is deleted
            entity.HasOne(ql => ql.Quote)
                .WithMany(q => q.LineItems)
                .HasForeignKey(li => li.QuoteId)
                .OnDelete(DeleteBehavior.Cascade);

            // prevents deletion of quote if service item is deleted
            entity.HasOne(ql => ql.ServiceItem)
                .WithMany()
                .HasForeignKey(ql => ql.ServiceItemId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ServiceItemEntity>(entity =>
        {
            entity.ToTable("service items");

            entity.HasKey(si => si.Id);

            entity.Property(si => si.BaseFee)
                .HasPrecision(10, 2);
            
            entity.Property(si => si.RatePerSqFt)
                .HasPrecision(10, 2);

            entity.Property(si => si.MinimumCharge)
                .HasPrecision(10, 2);
        });


    }

}