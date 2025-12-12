using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Core.Utilities.Results;
using DataAccess.Abstract;
using Entities.Concrete.Hygiene;
using MediatR;

namespace Business.Handlers.Hygiene.Questions.Queries;

public record GetQuestionsQuery([Required] int WorkPlace) : IRequest<IDataResult<List<Question>>>;

public class GetQuestionsQueryHandler : IRequestHandler<GetQuestionsQuery, IDataResult<List<Question>>>
{
    private IQuestionRepository _questionRepository;

    public GetQuestionsQueryHandler(IQuestionRepository questionRepository)
    {
        _questionRepository = questionRepository;
    }

    public async Task<IDataResult<List<Question>>> Handle(GetQuestionsQuery request,
        CancellationToken cancellationToken)
    {
        // CALISMA_YERI = 2 (ek sorular) ve request.WorkPlace (3) değerindeki soruları getir
        // "Makina, Ekipmanları ve Çevresi Temiz mi?" sorusunu hariç tut (Id = 1)
        var getQuestions = await _questionRepository
            .GetListAsync(x => (x.WorkPlace == request.WorkPlace || x.WorkPlace == 2) && x.Id != 1);

        return new SuccessDataResult<List<Question>>(getQuestions.ToList());
    }
}