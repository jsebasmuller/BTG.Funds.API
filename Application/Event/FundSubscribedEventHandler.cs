using MediatR;

public class FundSubscribedEventHandler : INotificationHandler<FundSubscribedEvent>
{
    private readonly INotificationService _notificationService;
    private readonly IClientRepository _clientRepository;
    private readonly IFundRepository _fundRepository;

    public FundSubscribedEventHandler(
        INotificationService notificationService,
        IClientRepository clientRepository,
        IFundRepository fundRepository)
    {
        _notificationService = notificationService;
        _clientRepository = clientRepository;
        _fundRepository = fundRepository;
    }

    public async Task Handle(FundSubscribedEvent notification, CancellationToken cancellationToken)
    {
        var client = await _clientRepository.GetByClientIdAsync(notification.ClientId);
        var fund = await _fundRepository.GetByFundIdAsync(notification.FundId);

        if (client != null && fund != null)
        {
            await _notificationService.SendSubscriptionNotification(
                client, fund, TransactionType.Subscription);
        }
    }
}