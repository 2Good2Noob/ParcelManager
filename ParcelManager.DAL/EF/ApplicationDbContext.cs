using Microsoft.EntityFrameworkCore;
using ParcelManager.Model.DataModels;

namespace ParcelManager.DAL.EF;

// =========================
// [ZADANIE 3.1] EF Core - DbContext + relacja 1..*
// =========================
public class ApplicationDbContext : DbContext
{
    public DbSet<Address> Addresses => Set<Address>();
    public DbSet<Parcel> Parcels => Set<Parcel>();

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Address>()
            .HasKey(a => a.Id);

        modelBuilder.Entity<Parcel>()
            .HasKey(p => p.Id);

        modelBuilder.Entity<Address>()
            .HasMany(a => a.Parcels)
            .WithOne(p => p.Address)
            .HasForeignKey(p => p.AddressId)
            .OnDelete(DeleteBehavior.Cascade);

        // Enum jako string w DB (czytelniejsze)
        modelBuilder.Entity<Parcel>()
            .Property(p => p.Status)
            .HasConversion<string>();

        // Required pola
        modelBuilder.Entity<Address>().Property(x => x.City).IsRequired();
        modelBuilder.Entity<Address>().Property(x => x.ZipCode).IsRequired();
        modelBuilder.Entity<Address>().Property(x => x.Street).IsRequired();
        modelBuilder.Entity<Address>().Property(x => x.BuildingNumber).IsRequired();
        modelBuilder.Entity<Address>().Property(x => x.Country).IsRequired();

        modelBuilder.Entity<Parcel>().Property(x => x.Title).IsRequired();
        modelBuilder.Entity<Parcel>().Property(x => x.SenderName).IsRequired();
        modelBuilder.Entity<Parcel>().Property(x => x.ReceiverName).IsRequired();
        modelBuilder.Entity<Parcel>().Property(x => x.CreatedAt).IsRequired();
    }
}
