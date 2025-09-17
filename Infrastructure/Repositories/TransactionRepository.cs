using MongoDB.Driver;

public class TransactionRepository : ITransactionRepository
{
    private readonly IMongoCollection<Transaction> _collection;

    public TransactionRepository(IMongoDatabase database)
    {
        _collection = database.GetCollection<Transaction>("Transactions");
        
        // Crear índices
        var clientIdIndex = Builders<Transaction>.IndexKeys.Ascending(t => t.ClientId);
        var fundIdIndex = Builders<Transaction>.IndexKeys.Ascending(t => t.FundId);
        var transactionIdIndex = Builders<Transaction>.IndexKeys.Ascending(t => t.TransactionId);
        
        _collection.Indexes.CreateMany(new[]
        {
            new CreateIndexModel<Transaction>(clientIdIndex),
            new CreateIndexModel<Transaction>(fundIdIndex),
            new CreateIndexModel<Transaction>(transactionIdIndex, new CreateIndexOptions { Unique = true })
        });
    }

    public async Task<Transaction> GetByIdAsync(string id)
    {
        return await _collection.Find(t => t.Id == id).FirstOrDefaultAsync();
    }

    public async Task<Transaction> GetByTransactionIdAsync(string transactionId)
    {
        return await _collection.Find(t => t.TransactionId == transactionId).FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<Transaction>> GetByClientIdAsync(string clientId)
    {
        return await _collection.Find(t => t.ClientId == clientId)
            .SortByDescending(t => t.TransactionDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Transaction>> GetByFundIdAsync(int fundId)
    {
        return await _collection.Find(t => t.FundId == fundId)
            .SortByDescending(t => t.TransactionDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Transaction>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        return await _collection.Find(t => t.TransactionDate >= startDate && t.TransactionDate <= endDate)
            .SortByDescending(t => t.TransactionDate)
            .ToListAsync();
    }

    public async Task AddAsync(Transaction transaction)
    {
        await _collection.InsertOneAsync(transaction);
    }

    public async Task UpdateAsync(Transaction transaction)
    {
        await _collection.ReplaceOneAsync(t => t.Id == transaction.Id, transaction);
    }

    public async Task DeleteAsync(string id)
    {
        await _collection.DeleteOneAsync(t => t.Id == id);
    }
}