public class ClientNotFoundException : Exception
{
    public ClientNotFoundException(string clientId) 
        : base($"Client with ID {clientId} not found") { }
}