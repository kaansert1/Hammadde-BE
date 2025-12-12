using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading;
using System.Threading.Tasks;
using Core.Utilities.Results;
using DataAccess.Abstract;
using MediatR;

namespace Business.Handlers.RawMaterials.Queries;

public record GetDistinctColorsQuery([Required] string StockCode) : IRequest<IDataResult<List<string>>>;

public class GetDistinctColorsQueryHandler : IRequestHandler<GetDistinctColorsQuery, IDataResult<List<string>>>
{
    private readonly IStockRepository _stockRepository;

    public GetDistinctColorsQueryHandler(IStockRepository stockRepository)
    {
        _stockRepository = stockRepository;
    }

    public async Task<IDataResult<List<string>>> Handle(GetDistinctColorsQuery request, CancellationToken cancellationToken)
    {
        var colors = await _stockRepository.GetDistinctColorsAsync(request.StockCode);
        return new SuccessDataResult<List<string>>(colors);
    }
}