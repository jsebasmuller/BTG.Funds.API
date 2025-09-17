using MediatR;

public record GetTransactionByIdQuery : IRequest<TransactionResponse>
{
    public required string TransactionId { get; init; }
}