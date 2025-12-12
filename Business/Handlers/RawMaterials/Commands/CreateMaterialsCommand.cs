using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using Business.Constants.Dat;
using Business.Handlers.Netsis;
using Business.Handlers.RawMaterials.Queries;
using Core.Aspects.Autofac.Logging;
using Core.Aspects.Autofac.Transaction;
using Core.CrossCuttingConcerns.Logging.Serilog.Loggers;
using Core.Utilities.Results;
using DataAccess.Abstract;
using DataAccess.Concrete.EntityFramework.Contexts;
using Entities.Concrete.Material;
using Entities.Dtos.Materials;
using Entities.Dtos.Materials.Print;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ServiceStack.DataAnnotations;


namespace Business.Handlers.RawMaterials.Commands;

public class CreateMaterialsCommand: IRequest<IDataResult<PrintDto>>
{
    [Required] public bool IsColor { get; set; }
    [Required] public string WorkOrder { get; set; } = null!;

    [Required] public short StaffId { get; set; }

    [Required] public short MachineId { get; set; }

    [Required] public short Shift { get; set; }

    [Required] public short EntranceWareHouse { get; set; }

    public List<MaterialsDto> Materials { get; set; } = new();
}

public class CreateRawMaterialUseCommandHandler: IRequestHandler<CreateMaterialsCommand, IDataResult<PrintDto>>
{
    private readonly IRawMaterialUseRepository _materialUseRepository;
    private readonly IRawMaterialRepository _rawMaterialRepository;
    private readonly IPaintUseRepository _paintUseRepository;
    private readonly IPaintRepository _paintRepository;
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;

    private Peksan23Context _context;

    public CreateRawMaterialUseCommandHandler(IRawMaterialUseRepository materialUseRepository,
        IRawMaterialRepository rawMaterialRepository, IMediator mediator, IPaintUseRepository paintUseRepository,
        IPaintRepository paintRepository, IMapper mapper, Peksan23Context context)
    {
        _materialUseRepository = materialUseRepository;
        _rawMaterialRepository = rawMaterialRepository;
        _mediator = mediator;
        _paintUseRepository = paintUseRepository;
        _paintRepository = paintRepository;
        _mapper = mapper;
        _context = context;
    }

    [LogAspect(typeof(MsSqlLogger))]
    [TransactionScopeAspectAsync]
    public async Task<IDataResult<PrintDto>> Handle(CreateMaterialsCommand request,
        CancellationToken cancellationToken)
    {
        // var checkVarilOnay = await _context.VarilOnays.AnyAsync(x => x.Onaylandi == false, cancellationToken);
        //
        // if ( checkVarilOnay )
        // {
        //     throw new Exception("Onaylanmamış Etiketler var Önce Onayla!!");
        // }

        var barrelId = !request.IsColor
            ? await _materialUseRepository.GetMaxBarrelId(request.WorkOrder)
            : await _paintUseRepository.GetMaxBarrelId(request.WorkOrder);

        foreach ( var material in request.Materials )
        {
            if ( material.Serial.Count == 0 )
                throw new Exception($"{Messages.SerialIsRequired} Stok Kodu: {material.StockCode}");


            var useRecord = new RawMaterialUse
            {
                CreatedAt = DateTime.Now,
                BarrelId = barrelId,
                WorkOrder = request.WorkOrder,
                StaffId = request.StaffId,
                MachineId = request.MachineId,
                Shift = request.Shift,
                StockCode = material.StockCode,
                SerialNo = null,
                Description = null,
                StharGcmik = material.Amount,
                ExitWareHouse = 303,
                EntranceWareHouse = request.EntranceWareHouse,
                Ratio = !request.IsColor ? material.Ratio : material.Ratio / 100,
                ReceteDegisim = request.IsColor ? 0 : null,
                Datno = null,
                SuskHata = null
            };
            if ( request.IsColor )
                _paintUseRepository.Add(_mapper.Map<PaintUse>(useRecord));
            else
                _materialUseRepository.Add(useRecord);

            foreach ( var serial in material.Serial )
            {
                var lot = await (_context.Tblseritras.Where(x => x.SeriNo == serial.SerialNo)
                    .Select(x => string.IsNullOrWhiteSpace(x.Acik1) ? x.Acik2 : x.Acik1)
                    .FirstOrDefaultAsync(cancellationToken));
                
                if (string.IsNullOrEmpty(lot))
                {
                    throw new Exception($"Seri numarası bulunamadı: {serial.SerialNo}");
                }

                var rawRecord = new RawMaterial
                {
                    BarrelId = barrelId,
                    WorkOrder = request.WorkOrder,
                    StockCode = material.StockCode,
                    SerialNo = serial.SerialNo,
                    Description = lot,
                    StharGcmik = serial.Amount,
                    Spent = 0,
                    UretId = 0,
                    Ratio = !request.IsColor ? serial.Ratio : serial.Ratio / 100
                };
                if ( request.IsColor )
                    _paintRepository.Add(_mapper.Map<Paint>(rawRecord));
                else
                    _rawMaterialRepository.Add(rawRecord);
            }
        }
        // rest kısmı buraya gelecek

        if ( request.IsColor )
        {
            await _paintUseRepository.SaveChangesAsync();
            await _paintRepository.SaveChangesAsync();
        }
        else
        {
            await _materialUseRepository.SaveChangesAsync();
            await _rawMaterialRepository.SaveChangesAsync();
        }

        var sendToNetsis = await _mediator.Send(new SendToNetsisCommand
        {
            IsColor = request.IsColor,
            WorkOrder = request.WorkOrder,
            BarrelId = barrelId,
            EntranceCode = request.EntranceWareHouse
        });
        if ( !sendToNetsis.Success )
        {
            await _mediator.Send(new DeleteMaterialsCommand
            {
                IsColor = request.IsColor,
                WorkOrder = request.WorkOrder,
                BarrelId = barrelId
            }); // girilen datlar geri silinecek

            throw new Exception(sendToNetsis.Message);
        }

        var getPrintData = await _mediator.Send(new GetDatPrintQuery
        {
            IsColor = request.IsColor,
            WorkOrder = request.WorkOrder,
            BarrelId = barrelId
        });

        return new SuccessDataResult<PrintDto>(data: getPrintData.Data, message: sendToNetsis.Message);
    }
}