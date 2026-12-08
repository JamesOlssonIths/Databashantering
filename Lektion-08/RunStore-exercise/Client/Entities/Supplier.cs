using System.Collections.Generic;

namespace Client.Entities;

public class Supplier:BasEntity
{
    public required string Name { get; set; }
    public List<Product> Products { get; set; } = [];
}
