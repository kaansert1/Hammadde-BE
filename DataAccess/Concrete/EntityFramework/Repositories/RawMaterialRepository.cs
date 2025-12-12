using Core.DataAccess.EntityFramework;
using DataAccess.Abstract;
using DataAccess.Concrete.EntityFramework.Contexts;
using Entities.Concrete.Material;

namespace DataAccess.Concrete.EntityFramework.Repositories;

public class RawMaterialRepository : EfEntityRepositoryBase<RawMaterial, Peksan23Context>,
    IRawMaterialRepository
{
    public RawMaterialRepository(Peksan23Context context) : base(context)
    {
    }
}