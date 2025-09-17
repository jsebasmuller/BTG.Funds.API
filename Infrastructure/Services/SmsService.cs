using Microsoft.Extensions.Options;

public class SmsService : ISmsService
{
    private readonly ILogger<SmsService> _logger;
    private readonly SmsSettings _smsSettings;

    public SmsService(IOptions<SmsSettings> smsSettings, ILogger<SmsService> logger)
    {
        _smsSettings = smsSettings.Value;
        _logger = logger;
    }

    public async Task SendSmsAsync(string to, string message)
    {
        try
        {
            // Implementación real usando Twilio, etc.
            _logger.LogInformation("Sending SMS to {To} with message: {Message}", to, message);
            
            // Simulación de envío de SMS
            await Task.Delay(100);
            
            _logger.LogInformation("SMS sent successfully to {To}", to);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending SMS to {To}", to);
            throw;
        }
    }

    public async Task SendBulkSmsAsync(IEnumerable<string> toNumbers, string message)
    {
        try
        {
            _logger.LogInformation("Sending bulk SMS to {Count} numbers", toNumbers.Count());
            
            foreach (var to in toNumbers)
            {
                await SendSmsAsync(to, message);
            }
            
            _logger.LogInformation("Bulk SMS sent successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending bulk SMS");
            throw;
        }
    }
}