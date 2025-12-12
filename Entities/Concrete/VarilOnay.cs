using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Concrete;

[Table("RpVarilOnay")]
public class VarilOnay
{
    [Column("id")] public int Id { get; set; }
    [Column("varilid")] public int VarilId { get; set; }
    [Column("datno")] [MaxLength(100)] public string DatNo { get; set; } = null!;
    [Column("isemrino")] [MaxLength(50)] public string Isemrino { get; set; } = null!;
    [Column("onaylandi")] public bool Onaylandi { get; set; }
    [Column("enjeksiyonOnay")] public bool EnjeksiyonOnay { get; set; }
}