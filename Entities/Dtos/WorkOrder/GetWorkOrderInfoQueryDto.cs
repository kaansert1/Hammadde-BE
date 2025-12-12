using Core.Entities;

namespace Entities.Dtos.WorkOrder;

public class GetWorkOrderInfoQueryDto:IDto
{
    public string WorkOrder { get; set; }
    public string Color { get; set; }
    public string StockCode { get; set; }
    public decimal Amount { get; set; }
}