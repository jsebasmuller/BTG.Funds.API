public abstract class DomainEvent
{
    public DateTime OccurredOn { get; protected set; }
    public string EventType { get; protected set; }

    protected DomainEvent()
    {
        OccurredOn = DateTime.UtcNow;
        EventType = GetType().Name;
    }
}