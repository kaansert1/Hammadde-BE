using Core.Entities;

namespace Entities.Dtos.Materials.Print;

public class DatDetailDto : IDto
{
    public string StockName { get; set; }
    public string LotNo { get; set; }
    public string StockCode { get; set; }
    public string GroupName { get; set; }
    public decimal Amount { get; set; }
    public decimal Ratio { get; set; }
}