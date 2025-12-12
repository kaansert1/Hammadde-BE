using Core.Entities;

namespace Entities.Dtos.NetsisRest;

public class NetsisLoginDto : IDto
{
    public string EndPoint { get; set; }
    public string DbUser { get; set; }
    public string DbPassword { get; set; }
    public string NetsisUser { get; set; }
    public string NetsisPassword { get; set; }
    public string Database { get; set; }
}