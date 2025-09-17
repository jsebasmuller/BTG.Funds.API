public interface IClientRepository : IRepository<Client>
{
    Task<Client> GetByClientIdAsync(string clientId);
    Task<IEnumerable<Client>> GetAllAsync();
    Task<bool> ExistsAsync(string clientId);
}