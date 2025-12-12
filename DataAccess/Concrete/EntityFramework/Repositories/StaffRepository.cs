using Core.DataAccess.EntityFramework;
using DataAccess.Abstract;
using DataAccess.Concrete.EntityFramework.Contexts;
using Entities.Concrete.Entrance;

namespace DataAccess.Concrete.EntityFramework.Repositories;

public class StaffRepository : EfEntityRepositoryBase<Staff, Peksan23Context>, IStaffRepository
{
    public StaffRepository(Peksan23Context context) : base(context)
    {
    }
}