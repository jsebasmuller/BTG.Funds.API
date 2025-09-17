using Microsoft.Extensions.Options;
using MongoDB.Driver;

public class UnitOfWork : IUnitOfWork
{
    private readonly IMongoClient _client;
    private readonly IClientSessionHandle _session;
    private readonly IMongoDatabase _database;

    public UnitOfWork(IMongoClient client, IOptions<MongoDBSettings> settings)
    {
        _client = client;
        _session = _client.StartSession();
        _database = _client.GetDatabase(settings.Value.DatabaseName);
        _session.StartTransaction();
    }

    public async Task CommitAsync(CancellationToken cancellationToken = default)
    {
        await _session.CommitTransactionAsync(cancellationToken);
    }

    public async Task RollbackAsync(CancellationToken cancellationToken = default)
    {
        await _session.AbortTransactionAsync(cancellationToken);
    }

    public void Dispose()
    {
        _session?.Dispose();
        GC.SuppressFinalize(this);
    }
}