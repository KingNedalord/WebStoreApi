using Microsoft.EntityFrameworkCore;
using WebStoreApi.Models;

namespace WebStoreApi.Data;

public class WebStoreContext : DbContext
{
    public WebStoreContext(DbContextOptions<WebStoreContext> options) : base(options) { }

    public DbSet<Client> Clients { get; set; }
    public DbSet<Address> Addresses { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Supplier> Suppliers { get; set; }
    public DbSet<Image> Images { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Client>()
            .Property(c => c.Gender)
            .HasConversion<string>();
        
        modelBuilder.Entity<Client>()
            .HasOne(c => c.Address)
            .WithMany(a => a.Clients)
            .HasForeignKey(c => c.AddressId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Product>()
            .HasOne(p => p.Image)
            .WithOne(i => i.Product)
            .HasForeignKey<Product>(p => p.ImageId);

        modelBuilder.Entity<Product>()
            .Property(p => p.Price)
            .HasColumnType("decimal(18,2)");
        
        modelBuilder.Entity<Supplier>()
            .HasOne(s => s.Address)
            .WithMany(a => a.Suppliers)
            .HasForeignKey(s => s.AddressId)
            .OnDelete(DeleteBehavior.Restrict);
    }
    
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var products = ChangeTracker.Entries<Product>()
            .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

        foreach (var entry in products)
        {
            entry.Entity.LastUpdateDate = DateOnly.FromDateTime(DateTime.UtcNow);
        }

        return base.SaveChangesAsync(cancellationToken);
    }

}