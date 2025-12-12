namespace Entities.Dtos;

public class OneSignal
{
    public Platform IOS { get; set; } = null!;
    public Platform Android { get; set; } = null!;
    public string BasePath { get; set; } = null!;
}

public class Platform
{
    public string AppId { get; set; } = null!;
    public string ApiKey { get; set; } = null!;
}