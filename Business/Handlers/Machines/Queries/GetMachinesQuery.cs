using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Core.Utilities.Results;
using DataAccess.Abstract;
using Entities.Concrete.Entrance;
using MediatR;

namespace Business.Handlers.Machines.Queries;

public record GetMachinesQuery() : IRequest<IDataResult<List<Machine>>>;

public class GetMachinesQueryHandler :
    IRequestHandler<GetMachinesQuery, IDataResult<List<Machine>>>
{
    private IMachineRepository _machineRepository;

    public GetMachinesQueryHandler(IMachineRepository machineRepository)
    {
        _machineRepository = machineRepository;
    }


    public async Task<IDataResult<List<Machine>>> Handle(GetMachinesQuery request, CancellationToken cancellationToken)
    {
        var getMachines = await _machineRepository.GetListAsync();

        return new SuccessDataResult<List<Machine>>(getMachines.ToList());
    }
}