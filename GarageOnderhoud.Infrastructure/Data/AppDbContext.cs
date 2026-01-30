using GarageOnderhoud.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GarageOnderhoud.Infrastructure.Data;

/// <summary>
/// Application database context for Entity Framework Core.
/// </summary>
public class AppDbContext : DbContext
{
    /// <summary>
    /// Gets or sets a value indicating whether to seed initial data.
    /// </summary>
    public bool SeedDataEnabled { get; set; } = true;

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<Owner> Owners => Set<Owner>();
    public DbSet<MaintenanceRecord> MaintenanceRecords => Set<MaintenanceRecord>();
    public DbSet<UserPreference> UserPreferences => Set<UserPreference>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Vehicle configuration
        modelBuilder.Entity<Vehicle>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.LicensePlate).IsUnique();
            entity.Property(e => e.LicensePlate).IsRequired().HasMaxLength(20);
            entity.Property(e => e.Make).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Model).IsRequired().HasMaxLength(100);
            entity.Property(e => e.OwnerId).IsRequired();
            entity.HasQueryFilter(e => e.DeletedDate == null); // Soft delete filter

            entity.HasOne(v => v.Owner)
                .WithMany(o => o.Vehicles)
                .HasForeignKey(v => v.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(v => v.MaintenanceRecords)
                .WithOne(m => m.Vehicle)
                .HasForeignKey(m => m.VehicleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Owner configuration
        modelBuilder.Entity<Owner>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.City).IsRequired().HasMaxLength(100);
            entity.Property(e => e.PhoneNumber).IsRequired().HasMaxLength(20);
            entity.HasQueryFilter(e => e.DeletedDate == null);
        });

        // MaintenanceRecord configuration
        modelBuilder.Entity<MaintenanceRecord>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Headline).IsRequired().HasMaxLength(200);
            entity.Property(e => e.WorkDescription).HasMaxLength(4000);
            entity.Property(e => e.MaterialsUsed).HasMaxLength(2000);
            entity.HasQueryFilter(e => e.DeletedDate == null);
        });

        // UserPreference configuration
        modelBuilder.Entity<UserPreference>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Key).IsUnique();
            entity.Property(e => e.Key).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Value).IsRequired().HasMaxLength(500);
            entity.HasQueryFilter(e => e.DeletedDate == null); // Soft delete filter
        });

        // Seed data for development testing if enabled
        if (SeedDataEnabled)
        {
            SeedData(modelBuilder);
        }
    }

    /// <summary>
    /// Seeds initial development data.
    /// </summary>
    private static void SeedData(ModelBuilder modelBuilder)
    {
        // Seed owners FIRST (they don't depend on vehicles anymore)
        var owner1Id = Guid.Parse("11111111-1111-1111-1111-111111111112");
        var owner2Id = Guid.Parse("22222222-2222-2222-2222-222222222223");
        var owner3Id = Guid.Parse("33333333-3333-3333-3333-333333333334");

        modelBuilder.Entity<Owner>().HasData(
            new Owner
            {
                Id = owner1Id,
                Name = "Jan Jansen",
                City = "Amsterdam",
                PhoneNumber = "+31612345678",
                CreatedDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Owner
            {
                Id = owner2Id,
                Name = "Piet Pietersen",
                City = "Rotterdam",
                PhoneNumber = "+31623456789",
                CreatedDate = new DateTime(2024, 1, 2, 0, 0, 0, DateTimeKind.Utc)
            },
            new Owner
            {
                Id = owner3Id,
                Name = "Klaas Klaassen",
                City = "Utrecht",
                PhoneNumber = "+31634567890",
                CreatedDate = new DateTime(2024, 1, 3, 0, 0, 0, DateTimeKind.Utc)
            }
        );

        // Seed vehicles with OwnerId foreign key
        var vehicle1Id = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var vehicle2Id = Guid.Parse("22222222-2222-2222-2222-222222222222");
        var vehicle3Id = Guid.Parse("33333333-3333-3333-3333-333333333333");

        modelBuilder.Entity<Vehicle>().HasData(
            new Vehicle
            {
                Id = vehicle1Id,
                LicensePlate = "AB123CD",
                Make = "Toyota",
                Model = "Corolla",
                Year = 2020,
                OwnerId = owner1Id,
                CreatedDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Vehicle
            {
                Id = vehicle2Id,
                LicensePlate = "XY456ZZ",
                Make = "Volkswagen",
                Model = "Golf",
                Year = 2019,
                OwnerId = owner2Id,
                CreatedDate = new DateTime(2024, 1, 2, 0, 0, 0, DateTimeKind.Utc)
            },
            new Vehicle
            {
                Id = vehicle3Id,
                LicensePlate = "CD789GH",
                Make = "BMW",
                Model = "3 Series",
                Year = 2021,
                OwnerId = owner3Id,
                CreatedDate = new DateTime(2024, 1, 3, 0, 0, 0, DateTimeKind.Utc)
            }
        );

        // Seed maintenance records
        modelBuilder.Entity<MaintenanceRecord>().HasData(
            new MaintenanceRecord
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111113"),
                VehicleId = vehicle1Id,
                Headline = "APK keuring 2024",
                WorkDescription = "Jaarlijkse APK keuring uitgevoerd",
                MaterialsUsed = "",
                CreatedDate = new DateTime(2024, 2, 15, 10, 30, 0, DateTimeKind.Utc)
            },
            new MaintenanceRecord
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111114"),
                VehicleId = vehicle1Id,
                Headline = "Remblokken vervangen",
                WorkDescription = "Voor- en achterremblokken vervangen wegens slijtage",
                MaterialsUsed = "Bosch remblokken voor en achter",
                CreatedDate = new DateTime(2024, 3, 20, 14, 15, 0, DateTimeKind.Utc)
            },
            new MaintenanceRecord
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222224"),
                VehicleId = vehicle2Id,
                Headline = "Olie verversen",
                WorkDescription = "Motorolie en oliefilter vervangen volgens onderhoudsschema",
                MaterialsUsed = "5L Shell Helix 5W-30, Mann oliefilter",
                CreatedDate = new DateTime(2024, 2, 10, 9, 0, 0, DateTimeKind.Utc)
            },
            new MaintenanceRecord
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333335"),
                VehicleId = vehicle3Id,
                Headline = "Airco service",
                WorkDescription = "Airconditioning systeem gecontroleerd en bijgevuld",
                MaterialsUsed = "R134a koudemiddel",
                CreatedDate = new DateTime(2024, 4, 5, 11, 30, 0, DateTimeKind.Utc)
            }
        );
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // Auto-set CreatedDate and ModifyDate
        var entries = ChangeTracker.Entries<BaseEntity>();
        foreach (var entry in entries)
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedDate = DateTime.UtcNow;
                entry.Entity.Id = Guid.NewGuid();
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.ModifyDate = DateTime.UtcNow;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
