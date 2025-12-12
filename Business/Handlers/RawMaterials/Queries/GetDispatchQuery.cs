using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using Core.Utilities.Results;
using DataAccess.Concrete.EntityFramework.Contexts;
using Entities.Concrete.WorkOrder;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Business.Handlers.RawMaterials.Queries;

public record GetDispatchQuery
    ([Required] string WorkOrder, [Required] int BarrelKg, [Required] bool IsColor) : IRequest<
        IDataResult<List<WorkOrderDispatch>>>;

public class GetDispatchQueryHandler : IRequestHandler<GetDispatchQuery, IDataResult<List<WorkOrderDispatch>>>
{
    private readonly Peksan23Context _context;

    private readonly IMapper _mapper;

    public GetDispatchQueryHandler(Peksan23Context context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<IDataResult<List<WorkOrderDispatch>>> Handle(GetDispatchQuery request,
        CancellationToken cancellationToken)
    {
        if (!request.IsColor)
        {
            var getDispatches =
                await _context.WorkOrderDispatches.FromSqlInterpolated(
                        $"exec _rp_isemri_sevk_proc {request.WorkOrder},{request.BarrelKg}")
                    .ToListAsync(cancellationToken);

            return new SuccessDataResult<List<WorkOrderDispatch>>(getDispatches);
        }

        var getColorDispatches = await _context.PaintLists.Where(x => x.WorkOrder == request.WorkOrder)
            .ToListAsync(cancellationToken);

        var mapColor = _mapper.Map<List<WorkOrderDispatch>>(getColorDispatches);

        return new SuccessDataResult<List<WorkOrderDispatch>>(mapColor);
    }
}