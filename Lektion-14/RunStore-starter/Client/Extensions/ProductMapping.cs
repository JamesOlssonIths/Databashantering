using Client.DTOs;
using Core.Entities;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Client.Extensions;

public static class ProductMapping
{
    public static ProductListDto MapTo(this Product product)
    {
        return new ProductListDto
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            ItemNumber = product.ItemNumber,
            Supplier = product.Supplier is null ? "Saknas" : product.Supplier.Name
        };
    }
}
