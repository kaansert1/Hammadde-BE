using System.Threading.Tasks;
using Core.DataAccess;
using Entities.Concrete.Material;

namespace DataAccess.Abstract;

public interface IPaintUseRepository : IEntityRepository<PaintUse>
{
    public Task<int> GetMaxBarrelId(string workOrder);
}