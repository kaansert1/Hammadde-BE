using Core.DataAccess.EntityFramework;
using DataAccess.Abstract;
using DataAccess.Concrete.EntityFramework.Contexts;
using Entities.Concrete.Hygiene;

namespace DataAccess.Concrete.EntityFramework.Repositories;

public class QuestionRepository : EfEntityRepositoryBase<Question, Peksan23Context>, IQuestionRepository
{
    public QuestionRepository(Peksan23Context context) : base(context)
    {
    }
}