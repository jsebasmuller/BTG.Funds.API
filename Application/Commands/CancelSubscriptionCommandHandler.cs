using MediatR;

public class CancelSubscriptionCommandHandler : IRequestHandler<CancelSubscriptionCommand, TransactionResponse>
{
    private readonly IClientRepository _clientRepository;
    private readonly IFundRepository _fundRepository;
    private readonly ITransactionRepository _transactionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CancelSubscriptionCommandHandler(
        IClientRepository clientRepository,
        IFundRepository fundRepository,
        ITransactionRepository transactionRepository,
        IUnitOfWork unitOfWork)
    {
        _clientRepository = clientRepository;
        _fundRepository = fundRepository;
        _transactionRepository = transactionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<TransactionResponse> Handle(CancelSubscriptionCommand request, CancellationToken cancellationToken)
    {
        var client = await _clientRepository.GetByClientIdAsync(request.ClientId);
        var fund = await _fundRepository.GetByFundIdAsync(request.FundId);

        if (client is null) throw new ClientNotFoundException(request.ClientId);
        if (fund is null) throw new FundNotFoundException(request.FundId);

        client.CancelSubscription(fund);

        var subscription = client.Subscriptions.First(s => s.FundId == fund.FundId);
        var transaction = Transaction.CreateCancellation(
            client.ClientId, 
            fund.FundId, 
            fund.Name, 
            subscription.InvestedAmount
        );

        await _transactionRepository.AddAsync(transaction);
        await _unitOfWork.CommitAsync(cancellationToken);

        return new TransactionResponse
        {
            TransactionId = transaction.TransactionId,
            ClientId = transaction.ClientId,
            FundId = transaction.FundId,
            FundName = transaction.FundName,
            Type = transaction.Type,
            Amount = transaction.Amount,
            TransactionDate = transaction.TransactionDate,
            Message = "Cancelación exitosa"
        };
    }
}