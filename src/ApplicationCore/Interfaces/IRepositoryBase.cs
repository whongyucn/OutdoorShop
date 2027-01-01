using System;
using Ridgeline.ApplicationCore.Entities;

namespace Ridgeline.ApplicationCore.Interfaces;

public interface IRepositoryBase<T> where T : EntityBase
{
    Task<IReadOnlyList<T>> ListAllAsync();
    Task<T?> GetByIdAsync(int id);
    Task<T> AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(T entity);
}
