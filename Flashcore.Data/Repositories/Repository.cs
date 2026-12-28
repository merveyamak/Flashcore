using Flashcore.Core.Interfaces;
using Flashcore.Data.Context;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Flashcore.Data.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    private readonly AppDbContext _context;
    private readonly DbSet<T> _dbSet;

    public Repository(AppDbContext context)
    {
        _context = context;
        _dbSet = _context.Set<T>();
    }

    // GÜNCELLENEN METOT: Artık isteğe bağlı filtre (predicate) kabul ediyor
    public async Task<List<T>> GetAllAsync(Expression<Func<T, bool>>? predicate = null)
    {
        IQueryable<T> query = _dbSet;

        if (predicate != null)
        {
            query = query.Where(predicate); // Filtre gönderildiyse SQL sorgusuna WHERE ekler
        }

        return await query.ToListAsync();
    }

    public async Task<T?> GetAsync(Expression<Func<T, bool>> predicate)
        => await _dbSet.FirstOrDefaultAsync(predicate);

    // Dinamik Include Mekanizması
    public async Task<List<T>> GetAllWithIncludesAsync(params Expression<Func<T, object>>[] includes)
    {
        return await GetAllWithIncludesAsync(_ => true, includes);
    }

    public async Task<List<T>> GetAllWithIncludesAsync(
        Expression<Func<T, bool>> predicate,
        params Expression<Func<T, object>>[] includes)
    {
        IQueryable<T> query = _dbSet.Where(predicate);

        foreach (var include in includes)
        {
            query = query.Include(include);
        }

        return await query.ToListAsync();
    }

    public async Task<T?> GetByIdWithIncludesAsync(int id, params Expression<Func<T, object>>[] includes)
    {
        IQueryable<T> query = _dbSet;

        // Sadece tek bir nesne için include'ları bağlıyoruz
        foreach (var include in includes)
        {
            query = query.Include(include);
        }

        // EF Core'un nesneyi birincil anahtarından (Id) doğrudan izleyerek getirmesini sağlıyoruz
        return await query.FirstOrDefaultAsync(e => EF.Property<int>(e, "Id") == id);
    }

    public async Task<T?> GetByIdAsync(int id) => await _dbSet.FindAsync(id);

    public async Task AddAsync(T entity) => await _dbSet.AddAsync(entity);

    public void Update(T entity) => _dbSet.Update(entity);

    public void Delete(T entity) => _dbSet.Remove(entity);

    public async Task SaveAsync() => await _context.SaveChangesAsync();
}