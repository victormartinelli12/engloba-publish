using EnglobaSystem.Api.Domain.Abstractions;

namespace EnglobaSystem.Api.Domain.Out;

public interface IRepositoryBase<T> where T : Entity
{
    Task CreateAsync(T entity);
    Task Delete(T entity);
    Task Update(T entity);
    Task<T?> GetById(Guid id);
}