using System.ComponentModel.DataAnnotations;
using System.Threading;
using System.Threading.Tasks;
using Core.Utilities.Results;
using Entities.Concrete.Stock;
using MediatR;
using DataAccess.Abstract;

namespace Business.Handlers.RawMaterials.Queries;

public record GetStockSerialQuery(
    [Required] string StockCode,
    [Required] int PageSize = 10,
    [Required] int PageNumber = 1,
    string Color = null
) : IRequest<IDataResult<PaginationResponse<StockSerialInfo>>>;

public class GetStockSerialQueryHandler : IRequestHandler<GetStockSerialQuery, IDataResult<PaginationResponse<StockSerialInfo>>>
{
    private readonly IStockRepository _stockRepository;

    public GetStockSerialQueryHandler(IStockRepository stockRepository)
    {
        _stockRepository = stockRepository;
    }

    public async Task<IDataResult<PaginationResponse<StockSerialInfo>>> Handle(GetStockSerialQuery request,
        CancellationToken cancellationToken)
    {
        var getStockSerial = await _stockRepository.GetStockSerialsWithPaginationAsync(
            request.StockCode,
            request.PageSize,
            request.PageNumber,
            request.Color
        );

        return new SuccessDataResult<PaginationResponse<StockSerialInfo>>(getStockSerial);
    }
}