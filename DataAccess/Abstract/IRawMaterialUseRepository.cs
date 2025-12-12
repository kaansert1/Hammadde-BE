using System.Threading.Tasks;
using Core.DataAccess;
using Entities.Concrete.Material;

namespace DataAccess.Abstract;

public interface IRawMaterialUseRepository : IEntityRepository<RawMaterialUse>
{
    public Task<int> GetMaxBarrelId(string workOrder);
}