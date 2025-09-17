using MediatR;

public record GetTransactionHistoryQuery : IRequest<IEnumerable<TransactionResponse>>
{
    public required string ClientId { get; init; }
}