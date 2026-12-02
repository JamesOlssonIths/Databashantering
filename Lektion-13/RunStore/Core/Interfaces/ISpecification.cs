using System.Linq.Expressions;

namespace Core.Interfaces;

public interface ISpecification<T>
{
    // Detta är vår where fråga...
    Expression<Func<T, bool>>? Predicate { get; }
    // Sorteringsfrågor
    Expression<Func<T, object>>? OrderByAscending { get; }
    Expression<Func<T, object>>? OrderByDescending { get; }
}
