public class AlreadySubscribedException : Exception
{
    public AlreadySubscribedException(string name) 
        : base($"The user {name} already have this subscription") { }
}