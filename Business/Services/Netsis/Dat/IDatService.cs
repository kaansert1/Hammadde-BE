using System.Collections.Generic;
using System.Threading.Tasks;
using Core.Utilities.Results;
using NetOpenX.Rest.Client;
using NetOpenX.Rest.Client.Model.NetOpenX;

namespace Business.Services.Netsis.Dat;

public interface IDatService
{
    Task<string> GetDatNoAsync();
    Task<IResult> SlipsManagerAsync(oAuth2 oAuth2, ItemSlips invoice);
    ItemSlips Invoice(ItemSlipsHeader invoiceHeader, List<ItemSlipLines> slips);
}