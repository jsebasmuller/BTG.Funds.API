public class Client : Entity, IAggregateRoot
{
    public string ClientId { get; private set; }
    public string Name { get; private set; }
    public string Email { get; private set; }
    public string Phone { get; private set; }
    public decimal Balance { get; private set; }
    public NotificationPreference NotificationPreference { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    // Para MongoDB, no usamos una lista de suscripciones embebidas
    // Las suscripciones se almacenan en una colección separada
    public IReadOnlyCollection<Subscription> Subscriptions { get; private set; } = new List<Subscription>();

    private Client()
    {
        ClientId = string.Empty;
        Name = string.Empty;
        Email = string.Empty;
        Phone = string.Empty;
        Balance = 0m;
        NotificationPreference = NotificationPreference.Email;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
        Subscriptions = new List<Subscription>();
    }

    public Client(string clientId, string name, string email, string phone, decimal initialBalance = 500000m)
    {
        ClientId = clientId;
        Name = name;
        Email = email;
        Phone = phone;
        Balance = initialBalance;
        NotificationPreference = NotificationPreference.Email;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;

        Validate();
    }

    public void SubscribeToFund(Fund fund)
    {
        if (Balance < fund.MinimumAmount)
            throw new InsufficientBalanceException(fund.Name);

        Balance -= fund.MinimumAmount;
        UpdatedAt = DateTime.UtcNow;

        AddDomainEvent(new FundSubscribedEvent(ClientId, fund.FundId, fund.Name, fund.MinimumAmount));
    }

    public void CancelSubscription(Fund fund)
    {
        // La lógica de cancelación ahora se manejará en el Command Handler
        // ya que necesitamos acceder al repositorio de suscripciones
        UpdatedAt = DateTime.UtcNow;

        AddDomainEvent(new FundCancelledEvent(ClientId, fund.FundId, fund.Name, fund.MinimumAmount));
    }

    public void UpdateBalance(decimal newBalance)
    {
        if (newBalance < 0)
            throw new ArgumentException("Balance cannot be negative");

        Balance = newBalance;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateNotificationPreference(NotificationPreference preference)
    {
        NotificationPreference = preference;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateContactInfo(string email, string phone)
    {
        if (!string.IsNullOrWhiteSpace(email))
            Email = email;

        if (!string.IsNullOrWhiteSpace(phone))
            Phone = phone;

        UpdatedAt = DateTime.UtcNow;
    }

    private void Validate()
    {
        if (string.IsNullOrWhiteSpace(ClientId))
            throw new ArgumentException("Client ID cannot be empty");

        if (string.IsNullOrWhiteSpace(Name))
            throw new ArgumentException("Name cannot be empty");

        if (string.IsNullOrWhiteSpace(Email))
            throw new ArgumentException("Email cannot be empty");

        if (string.IsNullOrWhiteSpace(Phone))
            throw new ArgumentException("Phone cannot be empty");

        if (Balance < 0)
            throw new ArgumentException("Balance cannot be negative");
    }
}