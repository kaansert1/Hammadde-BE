using System.Threading;
using System.Threading.Tasks;
using Core.Utilities.Results;
using DataAccess.Abstract;
using MediatR;

namespace Business.Handlers.RawMaterials.Commands;

public class DeleteMaterialsCommand : IRequest<IResult>
{
    public bool IsColor { get; set; }
    public string WorkOrder { get; set; }
    public int BarrelId { get; set; }
}

public class DeleteMaterialsCommandHandler : IRequestHandler<DeleteMaterialsCommand, IResult>
{
    private IRawMaterialUseRepository _materialUseRepository;
    private IPaintUseRepository _paintUseRepository;
    private IRawMaterialRepository _materialRepository;
    private IPaintRepository _paintRepository;

    public DeleteMaterialsCommandHandler(IRawMaterialUseRepository materialUseRepository,
        IPaintUseRepository paintUseRepository, IRawMaterialRepository materialRepository,
        IPaintRepository paintRepository)
    {
        _materialUseRepository = materialUseRepository;
        _paintUseRepository = paintUseRepository;
        _materialRepository = materialRepository;
        _paintRepository = paintRepository;
    }

    public async Task<IResult> Handle(DeleteMaterialsCommand request, CancellationToken cancellationToken)
    {
        if (request.IsColor)
        {
            var useRecord = await _paintUseRepository
                .GetListAsync(x => x.WorkOrder == request.WorkOrder &&
                                   x.BarrelId == request.BarrelId);
            var rawRecord = await _paintRepository
                .GetListAsync(x => x.WorkOrder == request.WorkOrder &&
                                   x.BarrelId == request.BarrelId);

            foreach (var record in useRecord)
                _paintUseRepository.Delete(record);

            foreach (var record in rawRecord)
                _paintRepository.Delete(record);

            await _paintUseRepository.SaveChangesAsync();
            await _paintRepository.SaveChangesAsync();
        }
        else
        {
            var useRecord = await _materialUseRepository
                .GetListAsync(x => x.WorkOrder == request.WorkOrder &&
                                   x.BarrelId == request.BarrelId);

            var rawRecord = await _materialRepository
                .GetListAsync(x => x.WorkOrder == request.WorkOrder &&
                                   x.BarrelId == request.BarrelId);

            foreach (var record in useRecord)
                _materialUseRepository.Delete(record);

            foreach (var record in rawRecord)
                _materialRepository.Delete(record);

            await _materialUseRepository.SaveChangesAsync();
            await _materialRepository.SaveChangesAsync();
        }

        return new SuccessResult();
    }
}