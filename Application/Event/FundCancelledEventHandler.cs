#nullable enable
using MediatR;

public class FundCancelledEventHandler : INotificationHandler<FundCancelledEvent>
{
    private readonly INotificationService _notificationService;
    private readonly IClientRepository _clientRepository;
    private readonly IFundRepository _fundRepository;

    public FundCancelledEventHandler(
        INotificationService notificationService,
        IClientRepository clientRepository,
        IFundRepository fundRepository)
    {
        _notificationService = notificationService;
        _clientRepository = clientRepository;
        _fundRepository = fundRepository;
    }

    public async Task Handle(FundCancelledEvent notification, CancellationToken cancellationToken)
    {
        var client = await _clientRepository.GetByClientIdAsync(notification.ClientId);
        var fund = await _fundRepository.GetByFundIdAsync(notification.FundId);

        if (client is not null && fund is not null)
        {
            await _notificationService.SendSubscriptionNotification(
                client, fund, TransactionType.Cancellation);
        }
    }
}