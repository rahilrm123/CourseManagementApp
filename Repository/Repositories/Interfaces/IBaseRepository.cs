using System;
using System.ComponentModel;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using Domain.Common;

namespace Repository.Repositories.Interfaces;

public interface IBaseRepository<T> where T : BaseEntity
{
    Task AddAsync(T entity);
    void Update(T entity);
    void Delete(T entity);
    Task<List<T>> GetAll();
    Task<T?> GetById(int id);
    Task<List<T>> GetAllByConditionAsync(Expression<Func<T, bool>> predicate);

}
