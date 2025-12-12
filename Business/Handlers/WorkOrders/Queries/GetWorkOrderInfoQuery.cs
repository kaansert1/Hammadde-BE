using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Core.Aspects.Autofac.Logging;
using Core.CrossCuttingConcerns.Logging.Serilog.Loggers;
using Core.Utilities.Results;
using DataAccess.Concrete.EntityFramework.Contexts;
using Entities.Concrete.WorkOrder;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Business.Handlers.WorkOrders.Queries;

public class GetWorkOrderInfoQuery : IRequest<IDataResult<List<WorkOrderInfo>>>
{
    public required short MachineId { get; set; }
}

public class
    GetWorkOrderInfoQueryHandler : IRequestHandler<GetWorkOrderInfoQuery, IDataResult<List<WorkOrderInfo>>>
{
    private Peksan23Context _context;

    public GetWorkOrderInfoQueryHandler(Peksan23Context context)
    {
        _context = context;
    }

    [LogAspect(typeof(MsSqlLogger))]
    public async Task<IDataResult<List<WorkOrderInfo>>> Handle(GetWorkOrderInfoQuery request,
        CancellationToken cancellationToken)
    {
        var getInfo =
            await _context.WorkOrderInfos
                .Where(x => x.WareHouseCode == request.MachineId)
                .ToListAsync(cancellationToken);

        return new SuccessDataResult<List<WorkOrderInfo>>(getInfo);
    }
}