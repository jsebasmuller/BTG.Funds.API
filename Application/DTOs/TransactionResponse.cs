public class TransactionResponse
{
    public string TransactionId { get; set; } = string.Empty;
    public string ClientId { get; set; } = string.Empty;
    public int FundId { get; set; }
    public string FundName { get; set; } = string.Empty;
    public TransactionType Type { get; set; }
    public decimal Amount { get; set; }
    public DateTime TransactionDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}