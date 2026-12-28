using System.Linq.Expressions;

namespace Flashcore.Core.Interfaces;

public interface IRepository<T> where T : class
{
    // Eski hali: Task<List<T>> GetAllAsync();
    // Yeni hali: İsteğe bağlı filtre parametresi ekledik
    Task<List<T>> GetAllAsync(Expression<Func<T, bool>>? predicate = null);

    Task<List<T>> GetAllWithIncludesAsync(params Expression<Func<T, object>>[] includes);
    Task<List<T>> GetAllWithIncludesAsync(
        Expression<Func<T, bool>> predicate,
        params Expression<Func<T, object>>[] includes);
    Task<T?> GetAsync(Expression<Func<T, bool>> predicate);
    Task<T?> GetByIdAsync(int id);
    Task<T?> GetByIdWithIncludesAsync(int id, params Expression<Func<T, object>>[] includes);
    Task AddAsync(T entity);
    void Update(T entity);
    void Delete(T entity);
    Task SaveAsync();
}