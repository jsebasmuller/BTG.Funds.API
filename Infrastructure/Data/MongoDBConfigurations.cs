using MongoDB.Bson.Serialization;

public static class MongoDBConfigurations
{
    public static void RegisterClassMaps()
    {
        BsonClassMap.RegisterClassMap<Client>(cm =>
        {
            cm.AutoMap();
            cm.MapMember(c => c.ClientId).SetElementName("clientId");
            cm.MapMember(c => c.Name).SetElementName("name");
            cm.MapMember(c => c.Email).SetElementName("email");
            cm.MapMember(c => c.Phone).SetElementName("phone");
            cm.MapMember(c => c.Balance).SetElementName("balance");
            cm.MapMember(c => c.NotificationPreference).SetElementName("notificationPreference");
            cm.MapMember(c => c.CreatedAt).SetElementName("createdAt");
            cm.MapMember(c => c.UpdatedAt).SetElementName("updatedAt");
            cm.SetIgnoreExtraElements(true);
        });

        BsonClassMap.RegisterClassMap<Subscription>(cm =>
        {
            cm.AutoMap();
            cm.MapMember(s => s.ClientId).SetElementName("clientId");
            cm.MapMember(s => s.FundId).SetElementName("fundId");
            cm.MapMember(s => s.InvestedAmount).SetElementName("investedAmount");
            cm.MapMember(s => s.SubscriptionDate).SetElementName("subscriptionDate");
            cm.MapMember(s => s.CancellationDate).SetElementName("cancellationDate");
            cm.MapMember(s => s.FundName).SetElementName("fundName");
            cm.MapMember(s => s.Status).SetElementName("status");
            cm.SetIgnoreExtraElements(true);
        });
    }
}