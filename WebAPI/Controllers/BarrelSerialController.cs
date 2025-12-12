using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Core.Utilities.Results;
using Entities.Concrete.Material;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DataAccess.Concrete.EntityFramework.Contexts;
using Entities.Dtos;
using Entities.Dtos.Materials;
using Microsoft.Extensions.Configuration;
using System;
using Core.Extensions;

namespace WebAPI.Controllers
{
    [Microsoft.AspNetCore.Mvc.Route("api/[controller]/[action]")]
    public class BarrelSerialController : BaseApiController
    {
        private readonly Peksan23Context _context;

        private IConfiguration _configuration;

        public BarrelSerialController(Peksan23Context context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }


        /// <summary>
        /// Yeni bir stok sevk kaydı oluşturur
        /// </summary>
        /// <param name="request">Stok sevk bilgileri</param>
        /// <returns>Oluşturulan stok sevk kaydı</returns>
        [Produces("application/json", "text/plain")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IDataResult<RPStokSevk>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
        [HttpPost]
        public async Task<IActionResult> CreateRPStokSevk([FromBody] List<RPStokSevkRequest> request)
        {
            // Requestteki tüm stok kodlarını al
            var requestStokKodlari = request.Select(s => s.StokKodu).ToList();

            // Tüm stok kodları için tek seferde kontrol yap
            var stokVarMi = (await _context.Tblstsabits
                .Where(x => requestStokKodlari.Contains(x.StokKodu))
                .CountAsync()) == requestStokKodlari.Count;

            if (!stokVarMi)
            {
                throw new Exception("Stok kodlarından bazıları sistemde bulunamadı");
            }


            foreach (var stok in request)
            {
                var stokSevk = new RPStokSevk
                {
                    StokKodu = stok.StokKodu,
                    Miktar = stok.Miktar,
                    CreatedDate = DateTime.Now,
                    SevkEdildi = false
                };
                _context.RPStokSevks.Add(stokSevk);
            }

            await _context.SaveChangesAsync();

            return Ok(new SuccessResult("Stok sevk kaydı başarıyla oluşturuldu"));
        }

        /// <summary>
        /// Get Work Orders with their last 4 barrels (amounts only)
        /// </summary>
        /// <response code="200"></response>
        [Produces("application/json", "text/plain")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IDataResult<object>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResult))]
        [HttpGet]
        public async Task<IActionResult> GetGroupedRawMaterialBarrelRemainings(bool isColor = false)
        {
            // 1. Önce açık iş emirlerini ve depo kodlarını bulalım
            var openWorkOrders = await _context.Tblisemris
                .Where(x => x.Kapali == "H")
                .Select(x => new { x.Isemrino, x.DepoKodu })
                .ToListAsync();

            var barrelRemaining = _configuration.GetSection("BarrelRemaining").Get<BarrelRemaining>();

            if (isColor)
            {
                // 2. Bu iş emirlerine ait varilleri gruplandırıp, her grup için son 4 varili alalım
                var paintResult = await _context.Paints
                    .Where(x => openWorkOrders.Select(w => w.Isemrino).Contains(x.WorkOrder) &&
                                (x.Spent == null || x.Spent != x.StharGcmik))
                    .GroupBy(x => x.WorkOrder)
                    .Select(g => new
                    {
                        WorkOrder = g.Key,
                        BarrelGroups = g.GroupBy(x => x.BarrelId)
                            .Select(b => new
                            {
                                BarrelId = b.Key,
                                TotalAmount = b.Sum(x => x.StharGcmik),
                                SpentAmount = b.Sum(x => x.Spent ?? 0),
                                RemainingAmount = b.Sum(x => x.StharGcmik - (x.Spent ?? 0))
                            })
                            .OrderByDescending(x => x.BarrelId)
                            .Take(4)
                            .ToList()
                    })
                    .ToListAsync();

                // 3. Her iş emri için gösterilen varillerin toplamını hesaplayalım
                var paintFinalResult = paintResult.Select(r => new
                {
                    r.WorkOrder,
                    openWorkOrders.FirstOrDefault(w => w.Isemrino == r.WorkOrder)?.DepoKodu,
                    Barrels = r.BarrelGroups,
                    TotalSummary = new
                    {
                        TotalAmount = r.BarrelGroups.Sum(b => b.TotalAmount),
                        TotalSpent = r.BarrelGroups.Sum(b => b.SpentAmount),
                        TotalRemaining = r.BarrelGroups.Sum(b => b.RemainingAmount)
                    }
                })
                    .Where(x => x.TotalSummary.TotalRemaining < barrelRemaining.Color)
                    .ToList();

                return Ok(paintFinalResult);
            }

            // 2. Bu iş emirlerine ait varilleri gruplandırıp, her grup için son 4 varili alalım
            var result = await _context.RawMaterials
                .Where(x => openWorkOrders.Select(w => w.Isemrino).Contains(x.WorkOrder) &&
                            (x.Spent == null || x.Spent != x.StharGcmik))
                .GroupBy(x => x.WorkOrder)
                .Select(g => new
                {
                    WorkOrder = g.Key,
                    BarrelGroups = g.GroupBy(x => x.BarrelId)
                        .Select(b => new
                        {
                            BarrelId = b.Key,
                            TotalAmount = b.Sum(x => x.StharGcmik),
                            SpentAmount = b.Sum(x => x.Spent ?? 0),
                            RemainingAmount = b.Sum(x => x.StharGcmik - (x.Spent ?? 0))
                        })
                        .OrderByDescending(x => x.BarrelId)
                        .Take(4)
                        .ToList()
                })
                .ToListAsync();

            // 3. Her iş emri için gösterilen varillerin toplamını hesaplayalım
            var finalResult = result.Select(r => new
            {
                r.WorkOrder,
                openWorkOrders.FirstOrDefault(w => w.Isemrino == r.WorkOrder)?.DepoKodu,
                Barrels = r.BarrelGroups,
                TotalSummary = new
                {
                    TotalAmount = r.BarrelGroups.Sum(b => b.TotalAmount),
                    TotalSpent = r.BarrelGroups.Sum(b => b.SpentAmount),
                    TotalRemaining = r.BarrelGroups.Sum(b => b.RemainingAmount)
                }
            })
                .Where(x => x.TotalSummary.TotalRemaining < barrelRemaining.Raw)
                .ToList();

            return Ok(finalResult);
        }

        /// <summary>
        /// Get distinct stock codes from open work order recipes with stock names
        /// </summary>
        /// <response code="200"></response>
        [Produces("application/json", "text/plain")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IDataResult<object>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResult))]
        [HttpGet]
        public async Task<IActionResult> RequestStockV2(bool allStock, bool raw)
        {
            var workorderQuery = _context.Tblisemris
                .Where(x => x.Kapali == "H");
            // 1. Önce açık iş emirlerini bulalım
            var openWorkOrders = await workorderQuery
                .AsNoTracking()
                .Select(x => x.Isemrino)
                .ToListAsync();

            var stockAmountQuery = workorderQuery
                .Join(_context.Tblisemrirecs, x => x.Isemrino, y => y.Isemrino, (x, y) => new
                {
                    x.Isemrino,
                    IsemriMiktar = x.Miktar,
                    y.HamKodu,
                    RecMiktar = y.Miktar
                })
                .GroupBy(g => new { g.HamKodu })
                .Select(s => new
                {
                    s.Key.HamKodu,
                    Amount = s.Sum(t => t.IsemriMiktar * t.RecMiktar)
                });


            var recipeQuery = _context.Tblisemrirecs.AsQueryable();

            if (allStock)
            {
                recipeQuery = recipeQuery.Where(x =>
                    raw
                        ? x.HamKodu.StartsWith("150-01")
                        : x.HamKodu.StartsWith("150-52"));
            }
            else
            {
                recipeQuery = recipeQuery.Where(x =>
                    raw
                        ? openWorkOrders.Contains(x.Isemrino) && x.HamKodu.StartsWith("150-01")
                        : openWorkOrders.Contains(x.Isemrino) && x.HamKodu.StartsWith("150-52"));
            }

            // 2. İş emirlerinin reçetelerinden stok kodlarını ve isimlerini çekelim
            var recipeStocks = await recipeQuery
                .Join(
                    _context.Tblstsabits,
                    recipe => recipe.HamKodu,
                    stock => stock.StokKodu,
                    (recipe, stock) => new
                    {
                        StockCode = recipe.HamKodu,
                        StockName = stock.StokAdi.NormalizeForSearch()
                    })
                .GroupJoin(
                    stockAmountQuery,
                    s => s.StockCode,
                    r => r.HamKodu,
                    (s, r) => new { s, r })
                .SelectMany(
                    x => x.r.DefaultIfEmpty(),
                    (x, r) => new
                    {
                        x.s.StockName,
                        x.s.StockCode,
                        Amount = r != null ? r.Amount : 0
                    })
                .Distinct()
                .AsNoTracking()
                .ToListAsync();

            var warehouseStockRemaining = await _context.Tblseritras
                .Where(x => recipeStocks.Select(s => s.StockCode).Contains(x.StokKodu) &&
                            (x.Depokod == 200 ||
                             x.Depokod == 201 ||
                             x.Depokod == 299 ||
                             x.Depokod == 300 ||
                             x.Depokod == 301 ||
                             x.Depokod == 302 ||
                             x.Depokod == 303
                            ))
                .GroupBy(g => g.StokKodu)
                .Select(s => new
                {
                    s.Key,
                    amount = s.Sum(t => t.Gckod == "G" ? t.Miktar : -1 * t.Miktar)
                })
                .AsNoTracking()
                .ToListAsync();


            var result = (from rs in recipeStocks
                          join ws in warehouseStockRemaining
                              on rs.StockCode equals ws.Key into wsGroup
                          from ws in wsGroup.DefaultIfEmpty()
                          select new
                          {
                              rs.StockCode,
                              rs.StockName,
                              WorkorderStockAmount = rs.Amount,
                              WarehouseStockAmount = ws?.amount ?? 0
                          }).ToList();


            // 3. Stok kodlarını hammadde ve boya olarak ayıralım
            var rawMaterials = result
                .Where(x => x.StockCode.StartsWith("150-01"))
                .Select((x, index) => new
                {
                    Id = index + 1,
                    Code = x.StockCode,
                    Name = x.StockName,
                    x.WorkorderStockAmount,
                    x.WarehouseStockAmount
                })
                .ToList();

            var paints = result
                .Where(x => x.StockCode.StartsWith("150-52"))
                .Select((x, index) => new
                {
                    Id = index + 1,
                    Code = x.StockCode,
                    Name = x.StockName,
                    x.WorkorderStockAmount,
                    x.WarehouseStockAmount
                })
                .ToList();

            var stocks = raw ? rawMaterials : paints;
            return Ok(stocks);
        }


        /// <summary>
        /// Get distinct stock codes from open work order recipes with stock names
        /// </summary>
        /// <response code="200"></response>
        [Produces("application/json", "text/plain")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IDataResult<object>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResult))]
        [HttpGet]
        public async Task<IActionResult> RequestStockCode(bool allStocks, bool? raw)
        {
            // 1. Önce açık iş emirlerini bulalım
            var openWorkOrders = await _context.Tblisemris
                .Where(x => x.Kapali == "H")
                .Select(x => x.Isemrino)
                .ToListAsync();


            var recipeQuery = _context.Tblisemrirecs.AsQueryable();

            if (allStocks)
            {
                if (raw is not null)
                {
                    recipeQuery = (raw == true
                        ? recipeQuery
                            .Where(x => (openWorkOrders.Contains(x.Isemrino) &&
                                         x.HamKodu.StartsWith("150-52")) ||
                                        x.HamKodu.StartsWith("150-01"))
                        : recipeQuery
                            .Where(x => (openWorkOrders.Contains(x.Isemrino) &&
                                         x.HamKodu.StartsWith("150-01")) ||
                                        x.HamKodu.StartsWith("150-52")));
                }
                else
                {
                    recipeQuery = recipeQuery
                        .Where(x =>
                            x.HamKodu.StartsWith("150-01") ||
                            x.HamKodu.StartsWith("150-52"));
                }
            }
            else
            {
                recipeQuery = recipeQuery
                    .Where(x => openWorkOrders.Contains(x.Isemrino) &&
                                (x.HamKodu.StartsWith("150-01") ||
                                 x.HamKodu.StartsWith("150-52")));
            }

            // 2. İş emirlerinin reçetelerinden stok kodlarını ve isimlerini çekelim
            var recipeStocks = await recipeQuery
                .Join(
                    _context.Tblstsabits,
                    recipe => recipe.HamKodu,
                    stock => stock.StokKodu,
                    (recipe, stock) => new
                    {
                        StockCode = recipe.HamKodu,
                        StockName = stock.StokAdi.NormalizeForSearch()
                    })
                .Distinct()
                .AsNoTracking()
                .ToListAsync();

            // 3. Stok kodlarını hammadde ve boya olarak ayıralım
            var rawMaterials = recipeStocks
                .Where(x => x.StockCode.StartsWith("150-01"))
                .Select((x, index) => new
                {
                    Id = index + 1,
                    Code = x.StockCode,
                    Name = x.StockName
                })
                .ToList();

            var paints = recipeStocks
                .Where(x => x.StockCode.StartsWith("150-52"))
                .Select((x, index) => new
                {
                    Id = index + 1,
                    Code = x.StockCode,
                    Name = x.StockName
                })
                .ToList();

            var result = new
            {
                RawMaterials = rawMaterials,
                Paints = paints
            };

            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> RemainingStocks()
        {
            // 1. Önce açık iş emirlerini bulalım
            var openWorkOrders = await _context.Tblisemris
                .Where(x => x.Kapali == "H")
                .Select(x => x.Isemrino)
                .ToListAsync();

            // 2. İş emirlerinin reçetelerinden stok kodlarını ve isimlerini çekelim
            var recipeStocks = await _context.Tblisemrirecs
                .Where(x => openWorkOrders.Contains(x.Isemrino) &&
                            (x.HamKodu.StartsWith("150-01") || x.HamKodu.StartsWith("150-52")))
                .ToListAsync();


            var seritraAmounts = await _context.Tblseritras
                .Where(x => recipeStocks
                                .Select(s => s.HamKodu)
                                .Contains(x.StokKodu) &&
                            x.Depokod == 303)
                .GroupBy(x => new { x.StokKodu, x.Depokod })
                .Select(s => new
                {
                    s.Key.StokKodu,
                    Amount = s.Sum(g => g.Gckod == "G" ? g.Miktar : -1 * g.Miktar)
                })
                .Where(ss => ss.Amount < 1500)
                .ToListAsync();

            return Ok(seritraAmounts);
        }
    }
}