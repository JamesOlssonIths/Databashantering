using Core.Entities;

namespace Core.Specifications;

public class ProductSpecification : BaseSpecification<Product>
{
    public ProductSpecification(string? searchValue) : base(c =>
        string.IsNullOrWhiteSpace(searchValue) || c.Name.ToLower().Contains(searchValue.ToLower())
    )
    {

    }
}
