public class FundResponse
{
    public int FundId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal MinimumAmount { get; set; }
    public string Category { get; set; } = string.Empty;
}