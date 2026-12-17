using System;
using System.Linq.Expressions;
using System.Net.Http.Headers;
using Domain.Common;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;
using Repository.Data;
using Repository.Repositories.Interfaces;

namespace Repository.Repositories;

public class BaseRepository<T> : IBaseRepository<T> where T : BaseEntity
{ 
    protected readonly AppDbContext _context;
    protected readonly DbSet<T> _dbSet;
    private static int _lastId = 0;

    public BaseRepository(AppDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public virtual async Task AddAsync(T entity)
    {
        entity.Id = ++_lastId;
        if (entity.CreatedDate == default)
            {
                entity.CreatedDate = DateTime.UtcNow;
            }

            await _dbSet.AddAsync(entity);
    }

    public virtual void Delete(T entity)
    {
        _dbSet.Remove(entity);
    }

    public virtual async Task<List<T>> GetAllAsync()
    {
        return await _dbSet.OrderBy(e => e.Id).ToListAsync();
    }

    public virtual async Task<List<T>> GetAllByConditionAsync(Expression<Func<T, bool>> predicate)
    {
        return await _dbSet.Where(predicate).ToListAsync();
    }

    public virtual async Task<T?> GetByIdAsync(int id)
    {
        return await _dbSet.FirstOrDefaultAsync(a => a.Id == id);
    }

    public void Update(T entity)
    {
        _dbSet.Update(entity);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
