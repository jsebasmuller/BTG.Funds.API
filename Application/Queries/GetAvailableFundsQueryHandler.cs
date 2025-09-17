using MediatR;

public class GetAvailableFundsQueryHandler : IRequestHandler<GetAvailableFundsQuery, IEnumerable<FundResponse>>
{
    private readonly IFundRepository _fundRepository;

    public GetAvailableFundsQueryHandler(IFundRepository fundRepository)
    {
        _fundRepository = fundRepository;
    }

    public async Task<IEnumerable<FundResponse>> Handle(GetAvailableFundsQuery request, CancellationToken cancellationToken)
    {
        var funds = await _fundRepository.GetAllAsync();
        
        return funds.Select(f => new FundResponse
        {
            FundId = f.FundId,
            Name = f.Name,
            MinimumAmount = f.MinimumAmount,
            Category = f.Category
        });
    }
}