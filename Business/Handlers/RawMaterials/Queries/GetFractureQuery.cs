using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using Core.Aspects.Autofac.Logging;
using Core.CrossCuttingConcerns.Logging.Serilog.Loggers;
using Core.Entities;
using Core.Utilities.Results;
using DataAccess.Abstract;
using Entities.Dtos.ConfigDtos;
using MediatR;
using Microsoft.Extensions.Configuration;

namespace Business.Handlers.RawMaterials.Queries;

public record GetFractureQuery : IRequest<IDataResult<List<FractureDto>>>;

public class GetFractureQueryHandler : IRequestHandler<GetFractureQuery, IDataResult<List<FractureDto>>>
{
    private readonly IStockRepository _stockRepository;

    private readonly IConfiguration _configuration;

    public GetFractureQueryHandler(IStockRepository stockRepository, IConfiguration configuration)
    {
        _stockRepository = stockRepository;
        _configuration = configuration;
    }

    [LogAspect(typeof(MsSqlLogger))]
    public async Task<IDataResult<List<FractureDto>>> Handle(GetFractureQuery request,
        CancellationToken cancellationToken)
    {
        var config = _configuration.GetSection("FractureProps").Get<FractureConfig>();

        var getShrink = await _stockRepository
            .GetSelectListAsync(t => new FractureDto
                {
                    StockCode = t.StokKodu,
                    StockName = t.StokAdi,
                    GroupCode = t.GrupKodu
                },
                x => x.StockCode.StartsWith(config.StockCode) && x.GroupCode == config.GroupCode);

        if (!getShrink.Any())
            throw new Exception("Kırma Bulunamadı!");

        return new SuccessDataResult<List<FractureDto>>(getShrink.ToList());
    }
}

public class FractureDto : IDto
{
    public string StockCode { get; set; }
    public string StockName { get; set; }
    [JsonIgnore] public string GroupCode { get; set; }
}