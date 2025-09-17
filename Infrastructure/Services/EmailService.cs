using Microsoft.Extensions.Options;

public class EmailService : IEmailService
{
    private readonly ILogger<EmailService> _logger;
    private readonly EmailSettings _emailSettings;

    public EmailService(IOptions<EmailSettings> emailSettings, ILogger<EmailService> logger)
    {
        _emailSettings = emailSettings.Value;
        _logger = logger;
    }

    public async Task SendEmailAsync(string to, string subject, string body)
    {
        try
        {
            // Implementación real usando SMTP, SendGrid, etc.
            _logger.LogInformation("Sending email to {To} with subject {Subject}", to, subject);
            
            // Simulación de envío de email
            await Task.Delay(100); // Simular delay de red
            
            _logger.LogInformation("Email sent successfully to {To}", to);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending email to {To}", to);
            throw;
        }
    }

    public async Task SendTemplateEmailAsync(string to, string templateName, object model)
    {
        try
        {
            // Implementación para emails con templates
            _logger.LogInformation("Sending template email to {To} with template {Template}", to, templateName);
            
            await Task.Delay(100);
            
            _logger.LogInformation("Template email sent successfully to {To}", to);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending template email to {To}", to);
            throw;
        }
    }
}