using Core.DataAccess;
using Entities.Concrete.WorkOrder;

namespace DataAccess.Abstract;

public interface IWorkOrderDetailRepository : IEntityRepository<WorkOrderDetail>
{
}