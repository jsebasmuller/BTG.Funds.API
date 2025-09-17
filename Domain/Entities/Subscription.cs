public class Subscription : Entity
{
    public string ClientId { get; private set; }
    public int FundId { get; private set; }
    public decimal InvestedAmount { get; private set; }
    public DateTime SubscriptionDate { get; private set; }
    public DateTime? CancellationDate { get; private set; }
    public string FundName { get; private set; }
    public string Status { get; private set; }

    private Subscription()
    {
        ClientId = string.Empty;
        FundName = string.Empty;
        Status = string.Empty;
    }

    public Subscription(string clientId, int fundId, decimal investedAmount, string fundName)
    {
        ClientId = clientId;
        FundId = fundId;
        InvestedAmount = investedAmount;
        SubscriptionDate = DateTime.UtcNow;
        FundName = fundName;
        Status = "Active";

        Validate();
    }

    public void Cancel()
    {
        CancellationDate = DateTime.UtcNow;
        Status = "Cancelled";
    }

    public void Reactivate()
    {
        CancellationDate = null;
        Status = "Active";
    }

    public void UpdateInvestedAmount(decimal newAmount)
    {
        if (newAmount <= 0)
            throw new ArgumentException("Invested amount must be greater than zero");

        InvestedAmount = newAmount;
    }

    private void Validate()
    {
        if (string.IsNullOrWhiteSpace(ClientId))
            throw new ArgumentException("Client ID cannot be empty");

        if (FundId <= 0)
            throw new ArgumentException("Fund ID must be greater than zero");

        if (InvestedAmount <= 0)
            throw new ArgumentException("Invested amount must be greater than zero");

        if (string.IsNullOrWhiteSpace(FundName))
            throw new ArgumentException("Fund name cannot be empty");
    }
}