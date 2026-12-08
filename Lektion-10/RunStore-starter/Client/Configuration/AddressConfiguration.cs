using Client.Entities;
using Microsoft.EntityFrameworkCore; // Nuget paket
using Microsoft.EntityFrameworkCore.Metadata.Builders; // kanske ett till nuget - EF.Desgin

namespace Client.Configuration; // namspacet så vi kan koppla till resterade delar av programet.
        // AddressConfiguration kopplar till RunstoreDb sedan som vi kan få rätt decorering på fälten som ska in i databasen
        //IEntityTypeConfiguration<Address> Är ett interface som låtter som låter mig flytta fluent Apin bort från DBContext för nsyggare kod
public class AddressConfiguration : IEntityTypeConfiguration<Address>
{   // Tack vare detta kan vi mappa hur tabellerna ska se ut i databasen.

    //To reduce the size of the OnModelCreating method all configuration for an entity type can be extracted to a separate class implementing IEntityTypeConfiguration<TEntity>.
    public void Configure(EntityTypeBuilder<Address> builder) // Builder är bara en var som används för att configuerar entityts typen
    {
        builder.ToTable("addresses"); // To.Table bestämmer nmanet på tabellen.
        builder.Property(a => a.Id).HasColumnName("id"); // Property är att vi kräver oss in i tabellen a=> a är bara en func(förstår inte rikgt ännu men en function
        // som tar in ger oss id) När vi har kommit in i propertyn kan vi bestämma saker. Genom olika klasser. HasColumnName för klarar sig själv.
        builder.Property(a => a.AddressTypeId).HasColumnName("addresstype_id"); // Återigen kräver in och går till klassen och ändrar det vill
                                            // ändrar namn      HasMaxLenght =  Bestämmer storleken variablen kan ha i databasen. .IsUniCode = Boolen empty betyder true. .IsRequired = not nullable
        builder.Property(a => a.AddressLine).HasColumnName("addressline").HasMaxLength(80).IsUnicode(false).IsRequired();
        builder.Property(a => a.PostalCodeId).HasColumnName("postalcode_id");

        builder.HasOne(at => at.AddressType) //Är en fluent api metod för att skapa förhållande Anting .WithMany för en till många förhållande eller .WithOne för ett till ett förhållande
        // WithMany skapar då en till Många förhållande i detta fall. En Address kan bara ha en AddressType medans AddressType kan ha flera addresser
            .WithMany(a => a.Addresses)                                                                                                        //   Name      id   AddressTypeid
            // Har en ForeginKey för att koppla samma tabellerna Med namet AddressType denna kommer finnas i tabellen Address och i AddressType. Ex Gatan 1 | 1 |     5     |
            .HasForeignKey(at => at.AddressTypeId)                                                                                            //   Gatan 2 | 2 |     5     |  Medans och inne i address typ finns det Address_id som då har 1 2.

            // OM vi inte sätter detta får vi On delate CASCADE vilket leder till att om vilket leder till att allt kring den tas bort ex . En beställnings order som innehåller OrderType om  beställningen tas brot tas ORderType bort med.
            .OnDelete(DeleteBehavior.Restrict);
    }
}
