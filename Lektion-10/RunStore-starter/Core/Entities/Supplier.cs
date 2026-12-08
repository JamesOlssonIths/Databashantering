using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Core.Entities;

public class Supplier : BaseEntity
{
    public required string Name { get; set; }
    public List<Product> Products { get; set; } = [];
    public List<Address> Addresses { get; set; } = [];
}
