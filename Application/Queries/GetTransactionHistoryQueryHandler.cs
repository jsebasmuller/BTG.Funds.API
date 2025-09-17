using MediatR;

public class GetTransactionHistoryQueryHandler : IRequestHandler<GetTransactionHistoryQuery, IEnumerable<TransactionResponse>>
{
    private readonly ITransactionRepository _transactionRepository;

    public GetTransactionHistoryQueryHandler(ITransactionRepository transactionRepository)
    {
        _transactionRepository = transactionRepository;
    }

    public async Task<IEnumerable<TransactionResponse>> Handle(GetTransactionHistoryQuery request, CancellationToken cancellationToken)
    {
        var transactions = await _transactionRepository.GetByClientIdAsync(request.ClientId);
        
        return transactions.Select(t => new TransactionResponse
        {
            TransactionId = t.TransactionId,
            ClientId = t.ClientId,
            FundId = t.FundId,
            FundName = t.FundName,
            Type = t.Type,
            Amount = t.Amount,
            TransactionDate = t.TransactionDate
        });
    }
}