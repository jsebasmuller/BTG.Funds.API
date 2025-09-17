using MongoDB.Driver;

public class FundRepository : IFundRepository
{
    private readonly IMongoCollection<Fund> _collection;

    public FundRepository(IMongoDatabase database)
    {
        _collection = database.GetCollection<Fund>("Funds");
        
        // Crear índice único para FundId
        var indexKeys = Builders<Fund>.IndexKeys.Ascending(f => f.FundId);
        var indexOptions = new CreateIndexOptions { Unique = true };
        _collection.Indexes.CreateOne(new CreateIndexModel<Fund>(indexKeys, indexOptions));
    }

    public async Task<Fund> GetByIdAsync(string id)
    {
        return await _collection.Find(f => f.Id == id).FirstOrDefaultAsync();
    }

    public async Task<Fund> GetByFundIdAsync(int fundId)
    {
        return await _collection.Find(f => f.FundId == fundId).FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<Fund>> GetAllAsync()
    {
        return await _collection.Find(_ => true).ToListAsync();
    }

    public async Task<IEnumerable<Fund>> GetByCategoryAsync(string category)
    {
        return await _collection.Find(f => f.Category == category).ToListAsync();
    }

    public async Task AddAsync(Fund fund)
    {
        await _collection.InsertOneAsync(fund);
    }

    public async Task UpdateAsync(Fund fund)
    {
        await _collection.ReplaceOneAsync(f => f.Id == fund.Id, fund);
    }

    public async Task DeleteAsync(string id)
    {
        await _collection.DeleteOneAsync(f => f.Id == id);
    }

    public async Task<bool> ExistsAsync(int fundId)
    {
        return await _collection.Find(f => f.FundId == fundId).AnyAsync();
    }
}