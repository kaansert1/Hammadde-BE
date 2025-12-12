using System;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;

namespace Entities.Concrete.Material;

[Table("_ERY_BOYA_KULLANIMI")]
public class PaintUse : IEntity
{
    public int Id { get; set; }

    [Column("TARIH")] public DateTime CreatedAt { get; set; }

    [Column("VARIL_ID")] public int BarrelId { get; set; }

    [Column("ISEMRINO")] public string WorkOrder { get; set; }

    [Column("PERSONEL_ID")] public short StaffId { get; set; }

    [Column("MAKINA_ID")] public short MachineId { get; set; }

    [Column("VARDIYA")] public short Shift { get; set; }

    [Column("STOK_KODU")] public string StockCode { get; set; }

    [Column("SERI_NO")] public string SerialNo { get; set; }

    [Column("ACIK1")] public string Description { get; set; }

    public decimal StharGcmik { get; set; }

    [Column("CIKIS_DEPO")] public short ExitWareHouse { get; set; }

    [Column("GIRIS_DEPO")] public short EntranceWareHouse { get; set; }

    [Column("ORAN")] public decimal Ratio { get; set; }

    [Column("RECETE_DEGISIM")] public int? RecipeChange { get; set; }

    public string Datno { get; set; }

    public string SuskHata { get; set; }
}