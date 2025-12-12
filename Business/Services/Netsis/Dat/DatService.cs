using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Core.Utilities.IoC;
using Core.Utilities.Results;
using DataAccess.Concrete.EntityFramework.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NetOpenX.Rest.Client;
using NetOpenX.Rest.Client.BLL;
using NetOpenX.Rest.Client.Model.Enums;
using NetOpenX.Rest.Client.Model.NetOpenX;

namespace Business.Services.Netsis.Dat;

public class DatService : IDatService
{
    private Peksan23Context _context;

    public DatService()
    {
        _context = ServiceTool.ServiceProvider.GetService<Peksan23Context>();
    }

    public async Task<string> GetDatNoAsync()
    {
        var result = await _context.DatNo.FirstAsync();

        var increaseDatNo = long.Parse(result.DatNo) + 1;


        return increaseDatNo.ToString().PadLeft(15, '0');
    }

    public async Task<IResult> SlipsManagerAsync(oAuth2 oAuth2, ItemSlips invoice)
    {
        ItemSlipsManager manager = new(oAuth2);
        var result = await manager.PostInternalAsync(invoice);

        if (!result.IsSuccessful)
        {
            throw new Exception($"Code = {result.ErrorCode}, Message = {result.ErrorDesc}");
        }

        return new SuccessResult(result.Message);
    }

    public ItemSlips Invoice(ItemSlipsHeader invoiceHeader, List<ItemSlipLines> slips)
    {
        ItemSlips invoice = new() { FaturaTip = JTFaturaTip.ftLokalDepo };

        invoice.FatUst = invoiceHeader;

        invoice.Kalems = slips;

        return invoice;
    }
}