using System;
using Core.DataAccess.EntityFramework;
using Core.Extensions;
using Core.Utilities.Results;
using DataAccess.Abstract;
using DataAccess.Concrete.EntityFramework.Contexts;
using Entities.Concrete.Stock;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Concrete.EntityFramework.Repositories;

public class StockRepository: EfEntityRepositoryBase<Tblstsabit, Peksan23Context>, IStockRepository
{
    private readonly Peksan23Context _context;

    public StockRepository(Peksan23Context context): base(context)
    {
        _context = context;
    }

    public async Task<List<string>> GetDistinctColorsAsync(string stockCode)
    {
        var colors = await _context.StockSerialInfos
            .Where(x => x.StockCode == stockCode && x.Color != null)
            .Select(x => x.Color)
            .Distinct()
            .ToListAsync();

        return colors
            .Select(x => x.NormalizeColor())
            .Distinct()
            .OrderBy(x => x)
            .ToList();
    }

    public async Task<PaginationResponse<StockSerialInfo>> GetStockSerialsWithPaginationAsync(
        string stockCode,
        int pageSize,
        int pageNumber,
        string search = null)
    {
        var query = _context.StockSerialInfos.Where(x => x.StockCode == stockCode);

        if ( !string.IsNullOrWhiteSpace(search) )
        {
            var normalizedColor = search.NormalizeForSearch();
            var searchPattern = $"%{normalizedColor}%";
            
            query = query.Where(x =>
                (EF.Functions.Like(x.Color, searchPattern) || EF.Functions.Like(x.LotNo, searchPattern) ||
                 EF.Functions.Like(x.SerialNo, searchPattern)));
        }

        var totalCount = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        var items = await query
            .OrderBy(y => y.StockCode)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PaginationResponse<StockSerialInfo>
        {
            Data = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalPages = totalPages,
            TotalCount = totalCount
        };
    }
}