using Core.DataAccess.EntityFramework;
using DataAccess.Abstract;
using DataAccess.Concrete.EntityFramework.Contexts;
using Entities.Concrete.WorkOrder;

namespace DataAccess.Concrete.EntityFramework.Repositories;

public class WorkOrderRecipeRepository : EfEntityRepositoryBase<WorkOrderRecipe, Peksan23Context>,
    IWorkOrderRecipeRepository

{
    public WorkOrderRecipeRepository(Peksan23Context context) : base(context)
    {
    }
}