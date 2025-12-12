using Core.DataAccess.EntityFramework;
using DataAccess.Abstract;
using DataAccess.Concrete.EntityFramework.Contexts;
using Entities.Concrete.Material;

namespace DataAccess.Concrete.EntityFramework.Repositories;

public class PaintRepository : EfEntityRepositoryBase<Paint, Peksan23Context>, IPaintRepository
{
    public PaintRepository(Peksan23Context context) : base(context)
    {
    }
}