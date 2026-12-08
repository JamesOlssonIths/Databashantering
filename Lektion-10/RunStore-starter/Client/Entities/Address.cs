using System.Collections.Generic;

namespace Client.Entities;

public class Address : BaseEntity
{
    public required string AddressLine { get; set; } // varnlig prop med req för att instanseria
    public int PostalCodeId { get; set; } // Detta skulle inte ha hållt i databasen Då vi använder CamelCase och _ mellan namn och id
    public int AddressTypeId { get; set; } // samma problem
    public AddressType AddressType { get; set; } = null!; // Detta är en aggregation och Med detta "BÖR" Ef
    // core fatta att tabellerna ska kopplas samman men ibland kan de behövas en hjälpande han
    public PostalCode PostalCode { get; set; } = null!; // här ser vi också .IsUniCode(); / .IsUniCode(flase);
    // medans detta Glömt namnet på vad det heter kankse till och med aggregations
    // skitsamma dett är ett många förhållande och EF core bör lösa detta också men fortfrnade häjlpade hand
    public List<Customer> Customers { get; set; } = [];
    // samma sak här är ett många till förhållande
    public List<Supplier> Suppliers { get; set; } = [];
}
