using MediatR;

public class GetTransactionByIdQueryHandler : IRequestHandler<GetTransactionByIdQuery, TransactionResponse>
{
    private readonly ITransactionRepository _transactionRepository;

    public GetTransactionByIdQueryHandler(ITransactionRepository transactionRepository)
    {
        _transactionRepository = transactionRepository;
    }

    public async Task<TransactionResponse> Handle(GetTransactionByIdQuery request, CancellationToken cancellationToken)
    {
        var transaction = await _transactionRepository.GetByTransactionIdAsync(request.TransactionId);
        
        if (transaction is null)
            throw new TransactionNotFoundException(request.TransactionId);

        return new TransactionResponse
        {
            TransactionId = transaction.TransactionId,
            ClientId = transaction.ClientId,
            FundId = transaction.FundId,
            FundName = transaction.FundName,
            Type = transaction.Type,
            Amount = transaction.Amount,
            TransactionDate = transaction.TransactionDate,
            Status = transaction.Status
        };
    }
}