using System.Linq.Expressions;
using Core.Interfaces;

namespace Core.Specifications;

public class BaseSpecification<T>(Expression<Func<T, bool>>? predicate) : ISpecification<T>
{
    public BaseSpecification() : this(null) { }

    // Detta är vår where fråga...
    public Expression<Func<T, bool>>? Predicate => predicate;
}
