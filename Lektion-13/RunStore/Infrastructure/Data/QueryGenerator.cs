using Core.Entities;
using Core.Interfaces;

namespace Infrastructure.Data;

public class QueryGenerator<T> where T : BaseEntity
{
    public IQueryable<T> CreateQuery(IQueryable<T> predicate, ISpecification<T> specification)
    {
        if (specification.Predicate is not null)
        {
            predicate = predicate.Where(specification.Predicate);
        }

        return predicate;
    }
}
