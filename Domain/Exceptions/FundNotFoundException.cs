public class FundNotFoundException : Exception
{
    public FundNotFoundException(int fundId) 
        : base($"Fund with Id {fundId} not found") { }
}