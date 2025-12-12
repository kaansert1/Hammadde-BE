using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Entities.Concrete;

[Table(nameof(GetLot)), Keyless]
public class GetLot
{
    [Column("seri_no")] public string? SeriNo { get; set; }
    public string? LotNo { get; set; }
}