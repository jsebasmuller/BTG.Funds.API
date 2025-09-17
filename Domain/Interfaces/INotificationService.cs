public interface INotificationService
{
    Task SendSubscriptionNotification(Client client, Fund fund, TransactionType transactionType);
    Task SendWelcomeNotification(Client client);
    Task SendBalanceAlert(Client client, decimal currentBalance);
    Task SendTransactionConfirmation(Transaction transaction);
}