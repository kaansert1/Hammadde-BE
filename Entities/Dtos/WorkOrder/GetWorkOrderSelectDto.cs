using System;

namespace Entities.Dtos.WorkOrder;

public class GetWorkOrderSelectDto
{
    public short DepoKodu { get; set; }
    public string StokKodu { get; set; }
    public string Yapkod { get; set; }
    public string Isemrino { get; set; }
    public decimal Miktar { get; set; }
    public DateTime Tarih { get; set; }
}