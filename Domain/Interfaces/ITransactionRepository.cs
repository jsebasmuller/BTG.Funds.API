public interface ITransactionRepository : IRepository<Transaction>
{
    Task<IEnumerable<Transaction>> GetByClientIdAsync(string clientId);
    Task<IEnumerable<Transaction>> GetByFundIdAsync(int fundId);
    Task<IEnumerable<Transaction>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<Transaction> GetByTransactionIdAsync(string transactionId);
}