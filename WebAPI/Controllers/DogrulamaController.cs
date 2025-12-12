using System;
using System.Threading.Tasks;
using Business.Handlers.RawMaterials.Queries;
using Core.Utilities.Results;
using DataAccess.Concrete.EntityFramework.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DogrulamaController: BaseApiController
{
    private Peksan23Context _context;


    public DogrulamaController(Peksan23Context context)
    {
        _context = context;
    }

    [HttpGet("[action]")]
    public async Task<IActionResult> DogrulanmamisEtiket()
    {
        var etiket = await _context.VarilOnays.FirstOrDefaultAsync(x => x.Onaylandi == false);

        if ( etiket is null )
        {
            return GetResponseOnlyResult(new SuccessResult("Doğrulanmamış etiket yok"));
        }

        var result = new
        {
            etiket.DatNo
        };

        return GetResponse(new SuccessDataResult<object>(data: result));
    }

    public class DogrulaRequest
    {
        public string Datno { get; set; }
    }

    [HttpPost("[action]")]
    public async Task<IActionResult> Dogrula([FromBody] DogrulaRequest request)
    {
        var etiket = await _context.VarilOnays.SingleOrDefaultAsync(x => x.DatNo == request.Datno);
        if ( etiket is null )
        {
            throw new Exception("bu datnoya ait Doğrulanmamış etiket yok!");
        }

        etiket.Onaylandi = true;

        _context.VarilOnays.Update(etiket);

        await _context.SaveChangesAsync();

        return GetResponseOnlyResult(new SuccessResult());
    }

    public class EtiketRequest
    {
        public string DatNo { get; set; }
    }

    [HttpGet("[action]")]
    public async Task<IActionResult> Etiket([FromQuery] string datno)
    {
        var checkIsPaint = await _context.PaintUses.FirstOrDefaultAsync(x => x.Datno == datno);

        if ( checkIsPaint is not null )
        {
            var varil = checkIsPaint;
            var getPrintData = await Mediator.Send(new GetDatPrintQuery
            {
                IsColor = true,
                WorkOrder = varil.WorkOrder,
                BarrelId = varil.BarrelId
            });
            return GetResponse(getPrintData);
        }
        else
        {
            var varil = await _context.RawMaterialUses.FirstOrDefaultAsync(x => x.Datno == datno);
            if ( varil is null )
            {
                throw new Exception("Bu datnoya göre etiket bulunamadı");
            }

            var getPrintData = await Mediator.Send(new GetDatPrintQuery
            {
                IsColor = false,
                WorkOrder = varil.WorkOrder,
                BarrelId = varil.BarrelId
            });
            return GetResponse(getPrintData);
        }
    }
}