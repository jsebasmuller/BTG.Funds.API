public class SubscriptionNotFoundException : Exception
{
    public SubscriptionNotFoundException(string clientId, int fundId) 
        : base($"Not found fund id {fundId} for client id {clientId}") { }
}