using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Entities.Dtos.Netsis;

[Keyless]
[Table("GetDatNo")]
public class GetDatNo : IDto
{
    [Column("DatNo")] public string DatNo { get; set; }
}