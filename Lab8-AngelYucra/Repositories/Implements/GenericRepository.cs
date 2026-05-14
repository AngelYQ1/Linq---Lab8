using System.Linq.Expressions;
using Lab8_AngelYucra.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab8_AngelYucra.Repositories.Implements;

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    protected readonly Lab8dbContext _context;
    protected readonly DbSet<T> _dbSet;

    public GenericRepository(Lab8dbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public IEnumerable<T> Find(Expression<Func<T, bool>> filter)
    {
        return _dbSet.Where(filter).ToList();
    }

    public T? GetById(int id)
    {
        return _dbSet.Find(id);
    }

    public void Add(T entity)
    {
        _dbSet.Add(entity);
    }

    public void Update(T entity)
    {
        _dbSet.Update(entity);
    }

    public void Delete(T entity)
    {
        _dbSet.Remove(entity);
    }
}
