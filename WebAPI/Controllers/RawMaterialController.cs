using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Business.Handlers.RawMaterials.Commands;
using Business.Handlers.RawMaterials.Queries;
using Core.Utilities.Results;
using Entities.Concrete.Stock;
using Entities.Concrete.WorkOrder;
using Entities.Dtos.ConfigDtos;
using Entities.Dtos.Materials.Print;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace WebAPI.Controllers
{
    [Route("api/rawMaterial")]
    [ApiController]
    public class RawMaterialController : BaseApiController
    {
        private IConfiguration _configuration;

        public RawMaterialController(IConfiguration configuration) => _configuration = configuration;

        /// <summary>
        /// List Barrels
        /// </summary>
        /// <response code="200"></response>
        [Produces("application/json", "text/plain")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<int>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResult))]
        [HttpGet("barrels")]
        public IActionResult GetBarrels()
        {
            var getBarrels = _configuration.GetSection("Barrels").Get<Barrels>();
            
            // Debug: Hangi değerlerin geldiğini logla
            if (getBarrels?.RawMaterial != null)
            {
                var beforeSort = string.Join(", ", getBarrels.RawMaterial);
                System.Diagnostics.Debug.WriteLine($"Barrels RawMaterial (before sort): {beforeSort}");
                getBarrels.RawMaterial = getBarrels.RawMaterial.OrderBy(x => x).ToList();
                var afterSort = string.Join(", ", getBarrels.RawMaterial);
                System.Diagnostics.Debug.WriteLine($"Barrels RawMaterial (after sort): {afterSort}");
                System.Diagnostics.Debug.WriteLine($"Barrels RawMaterial Count: {getBarrels.RawMaterial.Count}");
                
                // Console'a da yazdır (production'da görülebilmesi için)
                Console.WriteLine($"=== BARRELS DEBUG ===");
                Console.WriteLine($"RawMaterial Count: {getBarrels.RawMaterial.Count}");
                Console.WriteLine($"RawMaterial Values: {afterSort}");
                Console.WriteLine($"Contains 130: {getBarrels.RawMaterial.Contains(130)}");
                Console.WriteLine($"Contains 135: {getBarrels.RawMaterial.Contains(135)}");
                Console.WriteLine($"Contains 140: {getBarrels.RawMaterial.Contains(140)}");
                Console.WriteLine($"Contains 145: {getBarrels.RawMaterial.Contains(145)}");
            }
            
            if (getBarrels?.Color != null)
            {
                getBarrels.Color = getBarrels.Color.OrderBy(x => x).ToList();
            }

            return Ok(getBarrels);
        }

        /// <summary>
        /// List Shrinkage Ratios
        /// </summary>
        /// <response code="200"></response>
        [Produces("application/json", "text/plain")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<int>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResult))]
        [HttpGet("ratios")]
        public IActionResult GetRatios()
        {
            var getBarrels = _configuration.GetSection("FractureProps:Ratios").Get<List<int>>();

            return Ok(getBarrels);
        }

        /// <summary>
        /// List Stocks
        /// </summary>
        /// <response code="200"></response>
        [Produces("application/json", "text/plain")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<WorkOrderDispatch>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResult))]
        [HttpGet]
        public async Task<IActionResult> GetStocks([Required] string workOrder, [Required] int barrelKg,
            [Required] bool isColor)
        {
            var getDispatches = await Mediator.Send(new GetDispatchQuery(workOrder, barrelKg, isColor));

            return GetResponseOnlyResultData(getDispatches);
        }

        /// <summary>
        /// List fracture
        /// </summary>
        /// <response code="200"></response>
        [Produces("application/json", "text/plain")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<FractureDto>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResult))]
        [HttpGet("fracture")]
        public async Task<IActionResult> GetShrinkage()
        {
            var getDispatches = await Mediator.Send(new GetFractureQuery());

            return GetResponseOnlyResultData(getDispatches);
        }


        /// <summary>
        /// List Stock Serials
        /// </summary>
        /// <response code="200"></response>
        [Produces("application/json", "text/plain")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PaginationResponse<StockSerialInfo>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResult))]
        [HttpGet("stockSerial")]
        public async Task<IActionResult> GetStockSerials(
            [Required] string stockCode,
            [Required] int pageSize = 10,
            [Required] int pageNumber = 1,
            string search = null)
        {
            var getSerials = await Mediator.Send(new GetStockSerialQuery(stockCode, pageSize, pageNumber, search));
            return GetResponseOnlyResultData(getSerials);
        }

        /// <summary>
        /// Create Dat
        /// </summary>
        /// <response code="200"></response>
        [Produces("application/json", "text/plain")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<DatPrint>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResult))]
        [HttpPost]
        public async Task<IActionResult> PostDat(CreateMaterialsCommand req)
        {
            var createMaterials = await Mediator.Send(req);

            return GetResponseOnlyResultData(createMaterials);
        }

        // /// <summary>
        // /// Get Distinct Colors by Stock Code
        // /// </summary>
        // /// <response code="200"></response>
        // [Produces("application/json", "text/plain")]
        // [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<string>))]
        // [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResult))]
        // [HttpGet("colors")]
        // public async Task<IActionResult> GetDistinctColors([Required] string stockCode)
        // {
        //     var colors = await Mediator.Send(new GetDistinctColorsQuery(stockCode));
        //     return GetResponseOnlyResultData(colors);
        // }
    }
}