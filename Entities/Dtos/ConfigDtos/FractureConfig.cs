using System.Collections.Generic;
using Core.Entities;

namespace Entities.Dtos.ConfigDtos;

public class FractureConfig : IDto
{
    public string StockCode { get; set; }
    public string GroupCode { get; set; }
    public List<int> Ratios { get; set; } = new();
}