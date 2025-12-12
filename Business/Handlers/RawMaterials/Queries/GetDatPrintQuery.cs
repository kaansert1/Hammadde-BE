using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using Core.Utilities.Results;
using DataAccess.Concrete.EntityFramework.Contexts;
using Entities.Dtos.Materials.Print;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Business.Handlers.RawMaterials.Queries;

public class GetDatPrintQuery : IRequest<IDataResult<PrintDto>>
{
    public required bool IsColor { get; set; }
    public required string WorkOrder { get; set; }
    public required int BarrelId { get; set; }
}

public class GetDatPrintQueryHandler : IRequestHandler<GetDatPrintQuery, IDataResult<PrintDto>>
{
    private readonly Peksan23Context _context;
    private IMapper _mapper;

    public GetDatPrintQueryHandler(Peksan23Context context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<IDataResult<PrintDto>> Handle(GetDatPrintQuery request, CancellationToken cancellationToken)
    {
        PrintDto printResult = new();

        if (request.IsColor)
        {
            var getColorPrint = await _context.PaintPrints
                .Where(x => x.WorkOrder == request.WorkOrder &&
                            x.BarrelId == request.BarrelId)
                .ToListAsync(cancellationToken);
            var topDetail = getColorPrint.First();

            var printDetail = getColorPrint.Select(data => new DatDetailDto
                {
                    LotNo = data.SerialNo,
                    StockName = data.StockName,
                    StockCode = data.StockCode,
                    GroupName = data.GroupName,
                    Amount = data.Amount,
                    Ratio = data.Ratio
                })
                .ToList();

            var print = new PrintDto
            {
                DatNo = topDetail.DatNo,
                WorkOrder = topDetail.WorkOrder,
                BarrelId = topDetail.BarrelId,
                CreatedAt = topDetail.CreatedAt,
                StaffId = topDetail.StaffId,
                Staff = topDetail.Staff,
                MachineId = topDetail.MachineId,
                Stocks = printDetail
            };
            printResult = print;
        }
        else
        {
            var getrawPrint = await _context.RawMaterialPrints
                .Where(x => x.WorkOrder == request.WorkOrder &&
                            x.BarrelId == request.BarrelId)
                .ToListAsync(cancellationToken);

            var topDetail = getrawPrint.First();
            var printDetail = getrawPrint.Select(x => new DatDetailDto
            {
                LotNo = x.SerialNo,
                StockName = x.StockName,
                StockCode = x.StockCode,
                GroupName = x.GroupName,
                Amount = x.Amount,
                Ratio = x.Ratio
            });
            var print = new PrintDto
            {
                DatNo = topDetail.DatNo,
                WorkOrder = topDetail.WorkOrder,
                BarrelId = topDetail.BarrelId,
                CreatedAt = topDetail.CreatedAt,
                StaffId = topDetail.StaffId,
                Staff = topDetail.Staff,
                MachineId = topDetail.MachineId,
                Stocks = printDetail.ToList()
            };
            printResult = print;
        }

        return new SuccessDataResult<PrintDto>(printResult);
    }
}