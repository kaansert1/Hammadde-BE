using System.Collections.Generic;
using Core.Entities;

namespace Entities.Dtos.Materials;

public class DatNetsisDto : IDto
{
    public string WorkOrder { get; set; }
    public int MachineId { get; set; }
    public int BarrelId { get; set; }
    public List<MaterialsDto> Materials { get; set; } = new();
}