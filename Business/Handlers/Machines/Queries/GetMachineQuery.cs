using System;
using System.Threading;
using System.Threading.Tasks;
using Business.Constants.Dat;
using Core.Utilities.Results;
using DataAccess.Abstract;
using Entities.Concrete.Entrance;
using MediatR;

namespace Business.Handlers.Machines.Queries;

public record GetMachineQuery(int MachineId) : IRequest<IDataResult<Machine>>;

public class GetMachineQueryHandler : IRequestHandler<GetMachineQuery, IDataResult<Machine>>
{
    private IMachineRepository _machineRepository;

    public GetMachineQueryHandler(IMachineRepository machineRepository)
    {
        _machineRepository = machineRepository;
    }

    public async Task<IDataResult<Machine>> Handle(GetMachineQuery request, CancellationToken cancellationToken)
    {
        var getMachine = await _machineRepository.GetAsync(x => x.MachineId == request.MachineId.ToString());

        if (getMachine is null)
        {
            throw new Exception(Messages.MachineNotFound);
        }

        return new SuccessDataResult<Machine>(getMachine);
    }
}