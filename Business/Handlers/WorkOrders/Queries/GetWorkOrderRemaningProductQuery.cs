using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Core.Utilities.Results;
using DataAccess.Abstract;
using DataAccess.Concrete.EntityFramework.Contexts;
using Entities.Dtos.Product;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Business.Handlers.WorkOrders.Queries;

public class GetWorkOrderRemaningProductQuery: IRequest<IDataResult<ProducedDto>>
{
    public int MachineId { get; set; }
}

public class GetWorkOrderRemaningProductQueryHandler: IRequestHandler<GetWorkOrderRemaningProductQuery, IDataResult<ProducedDto>>
{
    private IWorkOrderDetailRepository _detailRepository;

    private Peksan23Context _context;

    public GetWorkOrderRemaningProductQueryHandler(IWorkOrderDetailRepository detailRepository, Peksan23Context context)
    {
        _detailRepository = detailRepository;
        _context = context;
    }

    public async Task<IDataResult<ProducedDto>> Handle(GetWorkOrderRemaningProductQuery request, CancellationToken cancellationToken)
    {
        var getWorkOrderDetail = await _detailRepository
            .Query()
            .Where(x => x.DepoKodu == request.MachineId &&
                        x.Kapali == "H")
            .SingleOrDefaultAsync(cancellationToken);

        if ( getWorkOrderDetail is null )
        {
            throw new Exception("Böyle bir işemri bulunamadı");
        }

        if (string.IsNullOrEmpty(getWorkOrderDetail.Yedek2))
        {
            throw new Exception($"İş emri Yedek2 alanı boş. Isemrino: {getWorkOrderDetail.Isemrino}");
        }

        var toBeProducedResult =
            await _context.UretilecekKolis
                .SingleOrDefaultAsync(x => x.Ciid == Convert.ToInt32(getWorkOrderDetail.Yedek2),
                    cancellationToken);

        if (toBeProducedResult == null)
        {
            throw new Exception($"Üretilecek koli bilgisi bulunamadı. MachineId: {request.MachineId}");
        }


        var producedResult = await _context.RpUretimSeris
            .CountAsync(x => x.Ciid == getWorkOrderDetail.Yedek2&&
                x.UretTip == 0, cancellationToken: cancellationToken);

        var remaining = toBeProducedResult.Value - producedResult;

        return new SuccessDataResult<ProducedDto>(new ProducedDto
        {
            ToBeProducedItem = toBeProducedResult,
            Produced = producedResult,
            Remaining = remaining
        });
    }
}