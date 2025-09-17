using MediatR;

public class FundCancelledEvent : DomainEvent, INotification
{
    public string ClientId { get; }
    public int FundId { get; }
    public string FundName { get; }
    public decimal Amount { get; }
    public FundCancelledEvent(string clientId, int fundId, string fundName, decimal amount)
    {
        ClientId = clientId;
        FundId = fundId;
        FundName = fundName;
        Amount = amount;
    }
}