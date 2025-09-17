public interface IRepository<T> where T : IAggregateRoot
{
    Task AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(string id);
}