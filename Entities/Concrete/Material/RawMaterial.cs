using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using Newtonsoft.Json;

namespace Entities.Concrete.Material;

[Table("+_ERY_HAMMADDE_VARILSERI")]
public class RawMaterial : IEntity
{
    public int Id { get; set; }

    [Column("VARIL_ID")] public int BarrelId { get; set; }

    [Column("ISEMRINO")] public string WorkOrder { get; set; }

    [Column("STOK_KODU")] public string StockCode { get; set; }

    [Column("SERI_NO")] public string SerialNo { get; set; }

    [Column("ACIK1")] public string Description { get; set; }

    public decimal StharGcmik { get; set; }

    [Column("HARCANAN")] public decimal? Spent { get; set; }

    [JsonIgnore] public int? UretId { get; set; }

    [Column("ORAN")] public decimal? Ratio { get; set; }
}