using EnglobaSystem.Api.Domain.Abstractions;
using EnglobaSystem.Api.Domain.Out;
using EnglobaSystem.Api.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace EnglobaSystem.Api.Infrastructure.Repositories;

public abstract class Repository<T>(AppDbContex db) : IRepositoryBase<T> where T : Entity
{
    protected readonly DbSet<T> DbSet = db.Set<T>();

    public virtual async Task CreateAsync(T entity) => await DbSet.AddAsync(entity);

    public virtual async Task Update(T entity) => await Task.Run(() => DbSet.Update(entity));

    public virtual async Task Delete(T entity) => await Task.Run(() => DbSet.Remove(entity));

    public virtual async Task<T?> GetById(Guid id) => await DbSet.FindAsync(id);
}