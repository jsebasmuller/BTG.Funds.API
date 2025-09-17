public interface ISmsService
{
    Task SendSmsAsync(string to, string message);
    Task SendBulkSmsAsync(IEnumerable<string> toNumbers, string message);
}