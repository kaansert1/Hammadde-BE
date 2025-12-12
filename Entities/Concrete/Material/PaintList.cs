using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Entities.Concrete.Material;

[Table("_ERY_BOYA_LISTE")]
[Keyless]
public class PaintList : IDto
{
    [Column("URUN_GRUBU")] public string ProductGroup { get; set; }
    [Column("ISEMRINO")] public string WorkOrder { get; set; }
    [Column("HAM_KODU")] public string RawCode { get; set; }
    [Column("STOK_ADI")] public string StockName { get; set; }
    [Column("ORAN")] public decimal Ratio { get; set; }
    [Column("ISEMRI_TOPLAM_KG")] public decimal TotalAmount { get; set; }
    [Column("SEVK_KG")] public decimal DispatchAmount { get; set; }
}