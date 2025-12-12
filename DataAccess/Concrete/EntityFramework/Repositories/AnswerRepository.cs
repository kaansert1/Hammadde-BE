using Core.DataAccess.EntityFramework;
using DataAccess.Abstract;
using DataAccess.Concrete.EntityFramework.Contexts;
using Entities.Concrete.Hygiene;

namespace DataAccess.Concrete.EntityFramework.Repositories;

public class AnswerRepository : EfEntityRepositoryBase<Answer, Peksan23Context>, IAnswerRepository
{
    public AnswerRepository(Peksan23Context context) : base(context)
    {
    }
}