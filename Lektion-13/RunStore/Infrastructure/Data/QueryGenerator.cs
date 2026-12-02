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
        }

        if (specification.OrderByAscending is not null)
        {
            predicate = predicate.OrderBy(specification.OrderByAscending); // c => c.Price
        }

        if (specification.OrderByDescending is not null)
        {
            predicate = predicate.OrderByDescending(specification.OrderByDescending);
        }

        return predicate;
    }
}
