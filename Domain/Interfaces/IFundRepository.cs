public interface IFundRepository : IRepository<Fund>
{
    Task<Fund> GetByFundIdAsync(int fundId);
    Task<IEnumerable<Fund>> GetAllAsync();
    Task<IEnumerable<Fund>> GetByCategoryAsync(string category);
    Task<bool> ExistsAsync(int fundId);
}