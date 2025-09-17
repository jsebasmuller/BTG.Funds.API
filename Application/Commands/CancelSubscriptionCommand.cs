using MediatR;

public record CancelSubscriptionCommand : IRequest<TransactionResponse>
{
    public required string ClientId { get; init; }
    public int FundId { get; init; }
}