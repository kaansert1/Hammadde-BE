using System.Collections.Generic;
using Core.Entities;

namespace Entities.Dtos.ConfigDtos;

public class Barrels : IDto
{
    public List<decimal> RawMaterial { get; set; }
    public List<decimal> Color { get; set; }
}