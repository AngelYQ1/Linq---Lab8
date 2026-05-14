using System.Linq.Expressions;

namespace Lab8_AngelYucra.Repositories;

public interface IGenericRepository<T> where T : class
{
    IEnumerable<T> Find(Expression<Func<T, bool>> filter);
    T? GetById(int id);
    void Add(T entity);
    void Update(T entity);
    void Delete(T entity);
}
