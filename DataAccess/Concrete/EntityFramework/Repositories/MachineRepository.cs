using Core.DataAccess.EntityFramework;
using DataAccess.Abstract;
using DataAccess.Concrete.EntityFramework.Contexts;
using Entities.Concrete.Entrance;

namespace DataAccess.Concrete.EntityFramework.Repositories;

public class MachineRepository : EfEntityRepositoryBase<Machine, Peksan23Context>, IMachineRepository
{
    public MachineRepository(Peksan23Context context) : base(context)
    {
    }
}