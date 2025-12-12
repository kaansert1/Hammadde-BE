using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Core.Utilities.Results;
using DataAccess.Abstract;
using Entities.Concrete.Entrance;
using MediatR;

namespace Business.Handlers.Staffs.Queries;

public record GetStaffsQuery(string WorkPlace) : IRequest<IDataResult<List<Staff>>>;

public class GetStaffsQueryHandler : IRequestHandler<GetStaffsQuery, IDataResult<List<Staff>>>
{
    private IStaffRepository _staffRepository;

    public GetStaffsQueryHandler(IStaffRepository staffRepository)
    {
        _staffRepository = staffRepository;
    }

    public async Task<IDataResult<List<Staff>>> Handle(GetStaffsQuery request, CancellationToken cancellationToken)
    {
        var getStaffs = await _staffRepository.GetListAsync(x => x.WorkPlace == request.WorkPlace);


        return new SuccessDataResult<List<Staff>>(getStaffs.ToList());
    }
}