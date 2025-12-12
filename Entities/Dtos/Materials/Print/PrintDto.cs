using System;
using System.Collections.Generic;
using Core.Entities;

namespace Entities.Dtos.Materials.Print;

public class PrintDto : IDto
{
    public string DatNo { get; set; }

    public string WorkOrder { get; set; }
    public int BarrelId { get; set; }
    public DateTime CreatedAt { get; set; }
    public short StaffId { get; set; }
    public string Staff { get; set; }
    public short MachineId { get; set; }
    public List<DatDetailDto> Stocks { get; set; } = new();
}