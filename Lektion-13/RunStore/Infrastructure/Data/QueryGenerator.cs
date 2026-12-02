using Core.Entities;
using Core.Interfaces;

namespace Infrastructure.Data;

public class QueryGenerator<T> where T : BaseEntity
{
    public static IQueryable<T> CreateQuery(IQueryable<T> predicate, ISpecification<T> specification)
    {
        if (specification.Predicate is not null)
        {
            predicate = predicate.Where(specification.Predicate); // c => c.Name.Contains('t-shirt')
            // c => c.Id = 10
            // c => c.FirstName == 'Michael'
            // c => c.AddressType == 1
        }

        return predicate;
    }
}
