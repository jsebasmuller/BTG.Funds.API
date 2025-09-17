public class TransactionHistoryResponse
{
    public IEnumerable<TransactionResponse> Transactions { get; set; } = new List<TransactionResponse>();
    public int TotalCount { get; set; }
    public decimal TotalAmount { get; set; }
}