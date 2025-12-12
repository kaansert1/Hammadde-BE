using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using Business.Services.Netsis.Dat;
using Business.Services.Netsis.NetsisLogin;
using Core.Utilities.Results;
using DataAccess.Abstract;
using DataAccess.Concrete.EntityFramework.Contexts;
using Entities.Concrete;
using Entities.Dtos.Materials;
using MediatR;
using NetOpenX.Rest.Client.Model.Enums;
using NetOpenX.Rest.Client.Model.NetOpenX;
using ServiceStack.DataAnnotations;

namespace Business.Handlers.Netsis;

public class SendToNetsisCommand: IRequest<IResult>
{
    public bool IsColor { get; set; }
    [Required] public string WorkOrder { get; set; } = null!;
    [Required] public int BarrelId { get; set; }
    [Required] public int EntranceCode { get; set; }
}

public class SendToNetsisCommandHandler: IRequestHandler<SendToNetsisCommand, IResult>
{
    private readonly IDatService _datService;
    private readonly IRawMaterialUseRepository _materialUseRepository;
    private readonly IRawMaterialRepository _rawMaterialRepository;
    private readonly IPaintUseRepository _paintUseRepository;
    private readonly IPaintRepository _paintRepository;
    private readonly IMapper _mapper;

    private Peksan23Context _context;

    public SendToNetsisCommandHandler(IDatService datService, IRawMaterialUseRepository materialUseRepository,
        IRawMaterialRepository rawMaterialRepository, IPaintUseRepository paintUseRepository,
        IPaintRepository paintRepository, IMapper mapper, Peksan23Context context)
    {
        _datService = datService;
        _materialUseRepository = materialUseRepository;
        _rawMaterialRepository = rawMaterialRepository;
        _paintUseRepository = paintUseRepository;
        _paintRepository = paintRepository;
        _mapper = mapper;
        _context = context;
    }

    public async Task<IResult> Handle(SendToNetsisCommand request, CancellationToken cancellationToken)
    {
        var netsisDto = await MaterialData(request);
        if ( netsisDto is null )
        {
            throw new Exception("Boya Veya Hammadde Sevkederken Hata Oluştu!");
        }

        Login netsisLogin = new();

        var login = await netsisLogin.GetToken();
        if ( !login.Success )
        {
            throw new Exception(login.Message);
        }

        var getDatNo = await _datService.GetDatNoAsync();
        var mapMaterial = _mapper.Map<List<ItemSlipLines>>(netsisDto.Materials);

        var invoice = _datService
            .Invoice(
                SlipHeader(getDatNo,
                    netsisDto.WorkOrder,
                    netsisDto.BarrelId),
                mapMaterial);

        var manager = await _datService.SlipsManagerAsync(login.Data, invoice);

        if ( !manager.Success )
        {
            throw new Exception(manager.Message);
        }

        foreach ( var material in netsisDto.Materials )
        {
            if ( !request.IsColor )
            {
                var getMaterialstocks = await _materialUseRepository
                    .GetAsync(x => x.WorkOrder == request.WorkOrder
                                   && x.StockCode == material.StockCode &&
                                   x.BarrelId == request.BarrelId);

                getMaterialstocks.Datno = getDatNo;
                _materialUseRepository.Update(getMaterialstocks);
            }
            else
            {
                var getPaintStocks = await _paintUseRepository
                    .GetAsync(x => x.WorkOrder == request.WorkOrder &&
                                   x.StockCode == material.StockCode &&
                                   x.BarrelId == request.BarrelId);
                getPaintStocks.Datno = getDatNo;
                _paintUseRepository.Update(getPaintStocks);
            }
        }

        if ( request.IsColor )
            await _paintUseRepository.SaveChangesAsync();
        else
            await _materialUseRepository.SaveChangesAsync();


        _context.VarilOnays.Add(new VarilOnay
        {
            DatNo = getDatNo,
            Onaylandi = false,
            VarilId = request.BarrelId,
            Isemrino = request.WorkOrder
        });

        await _context.SaveChangesAsync(cancellationToken);


        await netsisLogin.LogoutAsync();
        return new SuccessResult(message: manager.Message);
    }


    private ItemSlipsHeader SlipHeader(string datNo, string workOrder, int barrelId)
    {
        return new()
        {
            FATIRS_NO = datNo,
            TIPI = JTFaturaTipi.ft_Bos,
            AMBHARTUR = JTAmbarHarTur.htDepolar,
            Tarih = DateTime.UtcNow,
            FiiliTarih = DateTime.UtcNow,
            KDV_DAHILMI = false,
            Aciklama = $"{workOrder} / {barrelId}"
        };
    }


    private async Task<DatNetsisDto> MaterialData(SendToNetsisCommand request)
    {
        DatNetsisDto netsisDto = new();
        netsisDto.WorkOrder = request.WorkOrder;
        netsisDto.BarrelId = request.BarrelId;
        netsisDto.MachineId = request.EntranceCode;


        if ( !request.IsColor )
        {
            var getMaterialUse = await _materialUseRepository
                .GetListAsync(x => x.CreatedAt.Year >= DateTime.Now.Year &&
                                   x.BarrelId == request.BarrelId &&
                                   x.WorkOrder == request.WorkOrder);

            var getMaterialSerial = await _rawMaterialRepository
                .GetListAsync(x => x.WorkOrder == request.WorkOrder &&
                                   x.BarrelId == request.BarrelId);

            foreach ( var material in getMaterialUse )
            {
                var mapSerial =
                    _mapper.Map<List<MaterialsSerialDto>>(
                        getMaterialSerial.Where(x => x.StockCode == material.StockCode));

                netsisDto.Materials.Add(new MaterialsDto
                {
                    StockCode = material.StockCode,
                    Amount = material.StharGcmik,
                    Ratio = material.Ratio,
                    EntranceCode = material.EntranceWareHouse,
                    ExitCode = material.ExitWareHouse,
                    Serial = mapSerial
                });
            }
        }
        else
        {
            var getPaintUse = await _paintUseRepository
                .GetListAsync(x => x.CreatedAt.Year >= DateTime.Now.Year &&
                                   x.BarrelId == request.BarrelId &&
                                   x.WorkOrder == request.WorkOrder);

            var getPaintSerial = await _paintRepository
                .GetListAsync(x => x.WorkOrder == request.WorkOrder &&
                                   x.BarrelId == request.BarrelId);
            foreach ( var material in getPaintUse )
            {
                var mapSerial =
                    _mapper.Map<List<MaterialsSerialDto>>(getPaintSerial.Where(x => x.StockCode == material.StockCode));

                netsisDto.Materials.Add(new MaterialsDto
                {
                    StockCode = material.StockCode,
                    Amount = material.StharGcmik,
                    Ratio = material.Ratio,
                    EntranceCode = material.EntranceWareHouse,
                    ExitCode = material.ExitWareHouse,
                    Serial = mapSerial
                });
            }
        }

        return netsisDto;
    }
}