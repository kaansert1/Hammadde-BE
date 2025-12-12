using System.Linq;
using System.Threading.Tasks;
using Core.DataAccess.EntityFramework;
using DataAccess.Abstract;
using DataAccess.Concrete.EntityFramework.Contexts;
using Entities.Concrete.Material;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Concrete.EntityFramework.Repositories;

public class PaintUseRepository : EfEntityRepositoryBase<PaintUse, Peksan23Context>, IPaintUseRepository
{
    public PaintUseRepository(Peksan23Context context) : base(context)
    {
    }

    public async Task<int> GetMaxBarrelId(string workOrder)
    {
        var getMaterials = await Context.PaintUses
            .Select(x => new
            {
                WorkOrder = x.WorkOrder,
                BarrelId = x.BarrelId
            })
            .Where(x => x.WorkOrder == workOrder)
            .ToListAsync();

        if (getMaterials.Count < 1)
            return 1;
        return getMaterials.Max(x => x.BarrelId) + 1;
    }
}