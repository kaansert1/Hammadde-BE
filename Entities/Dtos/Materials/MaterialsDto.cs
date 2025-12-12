using System.Collections.Generic;
using System.Text.Json.Serialization;
using Core.Entities;
using ServiceStack.DataAnnotations;

namespace Entities.Dtos.Materials;

public class MaterialsDto : IDto
{
    [Required] public string StockCode { get; set; } = null!;

    [Required] public decimal Amount { get; set; }


    [Required] public decimal Ratio { get; set; }

    [JsonIgnore] public short EntranceCode { get; set; }
    [JsonIgnore] public short ExitCode { get; set; }

    [Required] public List<MaterialsSerialDto> Serial { get; set; } = new();
}