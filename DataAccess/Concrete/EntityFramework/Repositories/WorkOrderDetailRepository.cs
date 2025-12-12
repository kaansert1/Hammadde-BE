using Core.DataAccess.EntityFramework;
using DataAccess.Abstract;
using DataAccess.Concrete.EntityFramework.Contexts;
using Entities.Concrete.WorkOrder;

namespace DataAccess.Concrete.EntityFramework.Repositories;

public class WorkOrderDetailRepository : EfEntityRepositoryBase<WorkOrderDetail, Peksan23Context>,
    IWorkOrderDetailRepository
{
    public WorkOrderDetailRepository(Peksan23Context context) : base(context)
    {
    }
}