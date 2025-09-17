using MediatR;

public record GetAvailableFundsQuery : IRequest<IEnumerable<FundResponse>>;