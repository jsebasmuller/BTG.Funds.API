public class InsufficientBalanceException : Exception
{
    public InsufficientBalanceException(string name) 
        : base($"The user {name} has insufficient balance") { }
}