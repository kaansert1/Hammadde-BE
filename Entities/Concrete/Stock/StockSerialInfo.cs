using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Entities.Concrete.Stock;

[Keyless]
[Table("StockSerialInfo")]
public class StockSerialInfo : IEntity
{
    [JsonIgnore][Column("DEPO_KOD")] public short WareHouseCode { get; set; }
    [Column("STOK_KODU")] public string StockCode { get; set; }
    [Column("SERI_NO")] public string SerialNo { get; set; }
    [Column("ACIK1")] public string? LotNo { get; set; }
    [Column("ACIK2")] public string? Color { get; set; }
    [Column("MIKTAR")] public decimal Amount { get; set; }
}