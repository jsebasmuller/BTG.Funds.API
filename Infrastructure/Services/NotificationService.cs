public class NotificationService : INotificationService
{
    private readonly IEmailService _emailService;
    private readonly ISmsService _smsService;
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(
        IEmailService emailService, 
        ISmsService smsService,
        ILogger<NotificationService> logger)
    {
        _emailService = emailService;
        _smsService = smsService;
        _logger = logger;
    }

    public async Task SendSubscriptionNotification(Client client, Fund fund, TransactionType transactionType)
    {
        try
        {
            var message = transactionType == TransactionType.Subscription
                ? $"Se ha suscrito exitosamente al fondo {fund.Name} por un valor de ${fund.MinimumAmount:N0}"
                : $"Se ha cancelado exitosamente su suscripción al fondo {fund.Name}. Se han devuelto ${fund.MinimumAmount:N0} a su cuenta";

            var subject = transactionType == TransactionType.Subscription
                ? "Confirmación de Suscripción a Fondo"
                : "Confirmación de Cancelación de Fondo";

            if (client.NotificationPreference == NotificationPreference.Email)
            {
                await _emailService.SendEmailAsync(client.Email, subject, message);
            }
            else
            {
                await _smsService.SendSmsAsync(client.Phone, message);
            }

            _logger.LogInformation("Notification sent to client {ClientId} for {TransactionType}", 
                client.ClientId, transactionType);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending notification to client {ClientId}", client.ClientId);
            // No throw, just log the error to avoid breaking the main flow
        }
    }

    public async Task SendWelcomeNotification(Client client)
    {
        try
        {
            var message = $"Bienvenido a BTG Pactual, {client.Name}. Su saldo inicial es de ${client.Balance:N0}";
            var subject = "Bienvenido a BTG Pactual";

            if (client.NotificationPreference == NotificationPreference.Email)
            {
                await _emailService.SendEmailAsync(client.Email, subject, message);
            }
            else
            {
                await _smsService.SendSmsAsync(client.Phone, message);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending welcome notification to client {ClientId}", client.ClientId);
        }
    }

    public async Task SendBalanceAlert(Client client, decimal currentBalance)
    {
        try
        {
            if (currentBalance < 100000m) // Alerta si el saldo es menor a 100,000 COP
            {
                var message = $"Alerta de saldo: Su saldo actual es de ${currentBalance:N0}. Considere recargar su cuenta.";
                var subject = "Alerta de Saldo BTG Pactual";

                if (client.NotificationPreference == NotificationPreference.Email)
                {
                    await _emailService.SendEmailAsync(client.Email, subject, message);
                }
                else
                {
                    await _smsService.SendSmsAsync(client.Phone, message);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending balance alert to client {ClientId}", client.ClientId);
        }
    }

    public async Task SendTransactionConfirmation(Transaction transaction)
    {
        try
        {
            var message = transaction.Type == TransactionType.Subscription
                ? $"Transacción #{transaction.TransactionId}: Suscripción al fondo {transaction.FundName} por ${transaction.Amount:N0} realizada exitosamente."
                : $"Transacción #{transaction.TransactionId}: Cancelación del fondo {transaction.FundName} por ${transaction.Amount:N0} realizada exitosamente.";

            var subject = $"Confirmación de Transacción #{transaction.TransactionId}";

            // Aquí necesitarías obtener el cliente para saber su preferencia de notificación
            // Esto sería mejor manejado en el evento handler donde ya tienes el cliente

            await Task.CompletedTask; // Placeholder await to satisfy async method requirement
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending transaction confirmation for transaction {TransactionId}", 
                transaction.TransactionId);
        }
    }
}