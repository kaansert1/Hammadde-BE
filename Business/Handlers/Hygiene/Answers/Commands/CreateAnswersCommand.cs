using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Core.Aspects.Autofac.Logging;
using Core.Aspects.Autofac.Transaction;
using Core.CrossCuttingConcerns.Logging.Serilog.Loggers;
using Core.Utilities.Results;
using DataAccess.Abstract;
using Entities.Concrete.Hygiene;
using MediatR;

namespace Business.Handlers.Answers.Commands;

public class CreateAnswersCommand : IRequest<IResult>
{
    public List<Answer> Answers { get; set; } = new();
}

public class CreateAnswersCommandHandler : IRequestHandler<CreateAnswersCommand, IResult>
{
    private IAnswerRepository _answerRepository;

    public CreateAnswersCommandHandler(IAnswerRepository answerRepository)
    {
        _answerRepository = answerRepository;
    }

    [TransactionScopeAspectAsync]
    [LogAspect(typeof(MsSqlLogger))]
    public async Task<IResult> Handle(CreateAnswersCommand request, CancellationToken cancellationToken)
    {
        foreach (var answer in request.Answers)
            _answerRepository.Add(answer);

        await _answerRepository.SaveChangesAsync();

        return new SuccessResult();
    }
}