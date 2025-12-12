using Entities.Concrete.Product;

namespace Entities.Dtos.Product;

public class ProducedDto
{
    public float? Remaining { get; set; }
    public int? Produced { get; set; }
    public UretilecekKoli? ToBeProducedItem { get; set; } = null!;
}