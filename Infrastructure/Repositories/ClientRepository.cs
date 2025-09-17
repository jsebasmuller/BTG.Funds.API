using System.Reflection;
using MongoDB.Bson;
using MongoDB.Driver;

public class ClientRepository : IClientRepository
{
    private readonly IMongoCollection<Client> _collection;
    private readonly IMongoCollection<Subscription> _subscriptionsCollection;

    public ClientRepository(IMongoDatabase database)
    {
        _collection = database.GetCollection<Client>("Clients");
        _subscriptionsCollection = database.GetCollection<Subscription>("Subscriptions");
        
        // Crear índices
        var clientIdIndex = Builders<Client>.IndexKeys.Ascending(c => c.ClientId);
        var emailIndex = Builders<Client>.IndexKeys.Ascending(c => c.Email);
        var phoneIndex = Builders<Client>.IndexKeys.Ascending(c => c.Phone);
        
        _collection.Indexes.CreateMany(new[]
        {
            new CreateIndexModel<Client>(clientIdIndex, new CreateIndexOptions { Unique = true }),
            new CreateIndexModel<Client>(emailIndex, new CreateIndexOptions { Unique = true }),
            new CreateIndexModel<Client>(phoneIndex, new CreateIndexOptions { Unique = true })
        });
    }

    public async Task<Client> GetByIdAsync(string id)
    {
        return await _collection.Find(c => c.Id == id).FirstOrDefaultAsync();
    }

    public async Task<Client> GetByClientIdAsync(string clientId)
    {
        return await _collection.Find(c => c.ClientId == clientId).FirstOrDefaultAsync();
    }

    public async Task<Client?> GetClientWithSubscriptionsAsync(string clientId)
    {
        var client = await _collection.Find(c => c.ClientId == clientId).FirstOrDefaultAsync();
        if (client is null) return null;

        // Obtener suscripciones del cliente
        var subscriptions = await _subscriptionsCollection
            .Find(s => s.ClientId == clientId)
            .ToListAsync();

        // Usar reflexión para asignar las suscripciones (en un escenario real, esto se haría de mejor forma)
        var subscriptionsField = typeof(Client).GetField("_subscriptions", BindingFlags.NonPublic | BindingFlags.Instance);
        if (subscriptionsField != null)
        {
            subscriptionsField.SetValue(client, subscriptions);
        }

        return client;
    }

    public async Task<IEnumerable<Client>> GetAllAsync()
    {
        return await _collection.Find(_ => true).ToListAsync();
    }

    public async Task<IEnumerable<Client>> GetClientsByBalanceRangeAsync(decimal minBalance, decimal maxBalance)
    {
        return await _collection.Find(c => c.Balance >= minBalance && c.Balance <= maxBalance).ToListAsync();
    }

    public async Task<IEnumerable<Client>> GetClientsByNotificationPreferenceAsync(NotificationPreference preference)
    {
        return await _collection.Find(c => c.NotificationPreference == preference).ToListAsync();
    }

    public async Task AddAsync(Client client)
    {
        await _collection.InsertOneAsync(client);
    }

    public async Task UpdateAsync(Client client)
    {
        await _collection.ReplaceOneAsync(c => c.Id == client.Id, client);
    }

    public async Task DeleteAsync(string id)
    {
        await _collection.DeleteOneAsync(c => c.Id == id);
    }

    public async Task<bool> ExistsAsync(string clientId)
    {
        return await _collection.Find(c => c.ClientId == clientId).AnyAsync();
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        return await _collection.Find(c => c.Email == email).AnyAsync();
    }

    public async Task<bool> PhoneExistsAsync(string phone)
    {
        return await _collection.Find(c => c.Phone == phone).AnyAsync();
    }

    public async Task<decimal> GetTotalBalanceAsync()
    {
        var pipeline = new[]
        {
            new BsonDocument("$group", 
                new BsonDocument
                {
                    { "_id", BsonNull.Value },
                    { "TotalBalance", new BsonDocument("$sum", "$balance") }
                })
        };

        var result = await _collection.Aggregate<BsonDocument>(pipeline).FirstOrDefaultAsync();
        
        return result != null ? result["TotalBalance"].AsDecimal : 0;
    }

    public async Task<int> GetActiveSubscriptionsCountAsync(string clientId)
    {
        return (int)await _subscriptionsCollection.CountDocumentsAsync(s => s.ClientId == clientId);
    }

    public async Task UpdateBalanceAsync(string clientId, decimal newBalance)
    {
        var update = Builders<Client>.Update.Set(c => c.Balance, newBalance);
        await _collection.UpdateOneAsync(c => c.ClientId == clientId, update);
    }

    public async Task AddSubscriptionAsync(string clientId, Subscription subscription)
    {
        await _subscriptionsCollection.InsertOneAsync(subscription);
    }

    public async Task RemoveSubscriptionAsync(string clientId, int fundId)
    {
        await _subscriptionsCollection.DeleteOneAsync(s => s.ClientId == clientId && s.FundId == fundId);
    }

    private class BalanceResult
    {
        public decimal TotalBalance { get; set; }
    }
}