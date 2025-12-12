using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Entities.Concrete.WorkOrder;

[Keyless]
[Table("_RP_DAT_ISEMRI_INFO")]
public class WorkOrderInfo : IEntity
{
    [Column("ISEMRINO")] public string WorkOrder { get; set; }
    [Column("STOK_KODU")] public string StockCode { get; set; }
    [Column("RENK")] public string Color { get; set; }
    [Column("URETILECEK_KOLI_ADEDI")] public decimal Amount { get; set; }
    [JsonIgnore] [Column("DEPO_KODU")] public short WareHouseCode { get; set; }
}