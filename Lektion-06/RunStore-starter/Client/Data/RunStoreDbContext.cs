using System;
using Client.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Client.Data;

public class RunStoreDbContext : DbContext
{

    public DbSet<Product> Products { get; set; }

    public DbSet<Supplier> Suppliers {get; set;}


    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql("Host=ep-rapid-base-bjwuyem8.c-3.eu-west-2.aws.neon.tech; Database=runstoredb; Username=neondb_owner; Password=npg_JVt35SPvEBKO; SSL Mode=VerifyFull; Channel Binding=Require;");   
        //optionsBuilder.LogTo(Console.WriteLine, LogLevel.Information);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<Supplier>()
            .HasData(
                new Supplier
                {
                    Id = 1,
                    Name = "Acics",
                },
                new Supplier
                {
                    Id = 2,
                    Name = "Nike",
                },
                new Supplier
                {
                    Id = 3,
                    Name = "CLN Athletics",
                },
                new Supplier
                {
                    Id = 4,
                    Name = "Swix",
                }
            );

        modelBuilder.Entity<Product>().HasData(         
            new 
            {
                Id = 1,
                Name = "Löparskor Trail Pro",
                ItemNumber = "RS-1001",
                Description = "Lätta terrängskor med bra grepp och dämpning för längre pass.",
                ImageUrl = "https://example.com/images/trail-pro.jpg",
                Price = 1299,
                SupplierId = 1
            },
            new 
            {
                Id = 2,
                Name = "Löparstrumpor 3-pack",
                ItemNumber = "RS-2001",
                Description = "Andningsbara strumpor som minskar risken för skavsår.",
                ImageUrl = "https://example.com/images/trail-pro.jpg",
                Price = 199,    
                SupplierId = 2
            }
        );



    }
}
