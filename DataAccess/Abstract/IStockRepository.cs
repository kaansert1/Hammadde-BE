using Core.DataAccess;
using Core.Utilities.Results;
using Entities.Concrete.Stock;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DataAccess.Abstract;

public interface IStockRepository : IEntityRepository<Tblstsabit>
{
    Task<PaginationResponse<StockSerialInfo>> GetStockSerialsWithPaginationAsync(
        string stockCode,
        int pageSize,
        int pageNumber,
        string search = null
    );

    Task<List<string>> GetDistinctColorsAsync(string stockCode);
}