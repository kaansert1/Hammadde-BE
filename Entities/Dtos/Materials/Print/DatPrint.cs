using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;

namespace Entities.Dtos.Materials.Print;

public class DatPrint : IEntity
{
    [Column("DATNO")] public string DatNo { get; set; }
    [Key] [Column("ID")] public int Id { get; set; }

    [Column("STOK_ADI")] public string StockName { get; set; }
    [Column("STOK_KODU")] public string StockCode { get; set; }
    [Column("GRUP_ISIM")] public string GroupName { get; set; }
    [Column("ISEMRINO")] public string WorkOrder { get; set; }
    [Column("VARIL_ID")] public int BarrelId { get; set; }
    [Column("CIKIS_DEPO")] public short ExitCode { get; set; }
    [Column("STHAR_GCMIK")] public decimal Amount { get; set; }
    [Column("TARIH")] public DateTime CreatedAt { get; set; }
    [Column("SERI_NO")] public string SerialNo { get; set; }
    [Column("PERSONEL_ID")] public short StaffId { get; set; }
    [Column("PERSONEL")] public string Staff { get; set; }
    [Column("ORAN")] public decimal Ratio { get; set; }
    [Column("MAKINA_ID")] public short MachineId { get; set; }
}