public class Transaction : Entity, IAggregateRoot
{
    public string TransactionId { get; private set; }
    public string ClientId { get; private set; }
    public int FundId { get; private set; }
    public string FundName { get; private set; }
    public TransactionType Type { get; private set; }
    public decimal Amount { get; private set; }
    public DateTime TransactionDate { get; private set; }
    public string Status { get; private set; }

    private Transaction()
    {
        TransactionId = string.Empty;
        ClientId = string.Empty;
        FundName = string.Empty;
        Status = string.Empty;
    }

    public Transaction(string clientId, int fundId, string fundName, TransactionType type, decimal amount)
    {
        TransactionId = GenerateTransactionId();
        ClientId = clientId;
        FundId = fundId;
        FundName = fundName;
        Type = type;
        Amount = amount;
        TransactionDate = DateTime.UtcNow;
        Status = "Completed";
    }

    public static Transaction CreateSubscription(string clientId, int fundId, string fundName, decimal amount)
    {
        return new Transaction(clientId, fundId, fundName, TransactionType.Subscription, amount);
    }

    public static Transaction CreateCancellation(string clientId, int fundId, string fundName, decimal amount)
    {
        return new Transaction(clientId, fundId, fundName, TransactionType.Cancellation, amount);
    }

    public void MarkAsFailed(string? reason = null)
    {
        Status = "Failed";
        // Puedes agregar más lógica aquí para manejar transacciones fallidas
    }

    public void UpdateAmount(decimal newAmount)
    {
        if (newAmount <= 0)
            throw new ArgumentException("Amount must be greater than zero");

        Amount = newAmount;
    }

    private string GenerateTransactionId()
    {
        return $"TXN_{DateTime.UtcNow:yyyyMMddHHmmss}_{Guid.NewGuid().ToString("N").Substring(0, 8)}";
    }

    public override bool Equals(object? obj)
    {
        return obj is Transaction transaction &&
               TransactionId == transaction.TransactionId;
    }

    public override int GetHashCode()
    {
        return TransactionId.GetHashCode();
    }
}