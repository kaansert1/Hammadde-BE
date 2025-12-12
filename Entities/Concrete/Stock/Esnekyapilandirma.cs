using Core.Entities;

namespace Entities.Concrete.Stock;

public class Esnekyapilandirma : IEntity
{
    public string StokKodu { get; set; }

    public string Yapkod { get; set; }

    public string Ozkod { get; set; }

    public string Ozacik { get; set; }

    public string Degerkod { get; set; }

    public string Degeracik { get; set; }

    public string EngDesc { get; set; }
}