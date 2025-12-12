using Core.DataAccess.EntityFramework;
using DataAccess.Abstract;
using DataAccess.Concrete.EntityFramework.Contexts;
using Entities.Concrete.Stock;

namespace DataAccess.Concrete.EntityFramework.Repositories;

public class FlexibleRepository:EfEntityRepositoryBase<Esnekyapilandirma,Peksan23Context>,IFlexibleRepository
{
    public FlexibleRepository(Peksan23Context context) : base(context)
    {
    }
}