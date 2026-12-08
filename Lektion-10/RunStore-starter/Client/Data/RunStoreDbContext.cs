using Microsoft.EntityFrameworkCore;
using Client.Entities;
using Client.Configuration;

namespace Client.Data;

public class RunStoreDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<Product> Products { get; set; } // här bestömmer vi vilka klasser som ska tillhöra databasen.
    public DbSet<Supplier> Suppliers { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<SalesOrder> SalesOrders { get; set; }
    public DbSet<Address> Addresses { get; set; }
    public DbSet<AddressType> AddressTypes { get; set; }
    public DbSet<PostalCode> PostalCodes { get; set; }
    public DbSet<City> Cities { get; set; }
    public DbSet<Invoice> Invoices { get; set; }
    public DbSet<InvoiceType> InvoiceTypes { get; set; }

    // https://learn.microsoft.com/en-us/ef/core/modeling/
    //EF Core uses a metadata model to describe how the application's entity types are mapped to the underlying database.
    //  This model is built using a set of conventions - heuristics that look for common patterns.
    // The model can then be customized using mapping attributes (also known as data annotations) and/or calls to the ModelBuilder methods
    // (also known as fluent API) in OnModelCreating, both of which will override the configuration performed by conventions.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new SupplierConfiguration()); // Kopplar till Config där artibuter som vi vill ge Klassen i databasen - Så som varchar req osv...
        modelBuilder.ApplyConfiguration(new ProductConfiguration());
        modelBuilder.ApplyConfiguration(new CustomerConfiguration());
        modelBuilder.ApplyConfiguration(new AddressConfiguration());
        modelBuilder.ApplyConfiguration(new SalesOrderConfiguration());
        modelBuilder.ApplyConfiguration(new OrderItemsConfiguration());
        modelBuilder.ApplyConfiguration(new PostalCodeConfiguration());
        modelBuilder.ApplyConfiguration(new CityConfiguration());
        modelBuilder.ApplyConfiguration(new AddressTypeConfiguration());
        modelBuilder.ApplyConfiguration(new InvoiceTypeConfiguration());
        modelBuilder.ApplyConfiguration(new InvoiceConfiguration());

        modelBuilder.Entity<Supplier>()
                    .HasData(
                        new Supplier
                        {
                            Id = 1,
                            Name = "Asics"
                        }, new Supplier
                        {
                            Id = 2,
                            Name = "Nike"
                        }
                        , new Supplier
                        {
                            Id = 3,
                            Name = "CLN Athletics"
                        }, new Supplier
                        {
                            Id = 4,
                            Name = "Swix"
                        }
                    );

        modelBuilder.Entity<Product>().HasData(
            new
            {
                Id = 1,
                ItemNumber = "1000",
                Name = "Core 2000",
                ImageUrl = "https://res.cloudinary.com/softtech-dev/image/upload/v1786556514/shoe-1_qig4ut.jpg",
                Description = "Lorem ipsum dolor sit amet",
                Price = 1295M,
                SupplierId = 1
            },
            new
            {
                Id = 2,
                ItemNumber = "1001",
                Name = "Gel 27",
                ImageUrl = "https://res.cloudinary.com/softtech-dev/image/upload/v1786556530/shoe-3_qbzcwy.jpg",
                Description = "Lorem ipsum dolor sit amet",
                Price = 2295M,
                SupplierId = 2
            }
        );


    }
}
