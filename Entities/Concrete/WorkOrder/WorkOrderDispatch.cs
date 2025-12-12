using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Entities.Concrete.WorkOrder;

[Keyless]
public class WorkOrderDispatch : IEntity
{
    [Column("ISEMRINO")] public string WorkOrder { get; set; }
    [Column("URUN_GRUBU")] public string ProductGroup { get; set; }
    [Column("HAM_KODU")] public string RawCode { get; set; }
    [Column("STOK_ADI")] public string StockName { get; set; }
    [Column("ORAN")] public decimal Ratio { get; set; }
    [Column("ISEMRI_TOPLAM_KG")] public decimal TotalAmount { get; set; }
    [Column("SEVK_KG")] public decimal DispatchAmount { get; set; }
}