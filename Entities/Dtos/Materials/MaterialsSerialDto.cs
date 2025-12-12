using Core.Entities;
using ServiceStack.DataAnnotations;

namespace Entities.Dtos.Materials;

public class MaterialsSerialDto : IDto
{
    [Required] public string SerialNo { get; set; } = null!;
    [Required] public string LotNo { get; set; } = null!;
    [Required] public decimal Amount { get; set; }
    [Required] public decimal Ratio { get; set; }
}