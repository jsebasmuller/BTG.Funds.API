using MediatR;

public record SubscribeToFundCommand : IRequest<TransactionResponse>
{
    public required string ClientId { get; init; }
    public int FundId { get; init; }
}