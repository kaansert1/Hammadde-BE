using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using Business.Handlers.WorkOrders.Queries;
using Core.Utilities.Results;
using Entities.Dtos.WorkOrder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Route("api/workOrder")]
    [ApiController]
    public class WorkOrderController: BaseApiController
    {
        /// <summary>
        /// List Work Order Info
        /// </summary>
        /// <response code="200"></response>
        [Produces("application/json", "text/plain")]
        [ProducesResponseType(StatusCodes.Status200OK,
            Type = typeof(SuccessDataResult<GetWorkOrderInfoQueryDto>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResult))]
        [HttpGet]
        public async Task<IActionResult> GetWorkOrderInfo([Required] short machineId)
        {
            var getWorkOrderInfo = await Mediator.Send(new GetWorkOrderInfoQuery { MachineId = machineId });
            return GetResponseOnlyResultData(getWorkOrderInfo);
        }


        /// <summary>
        /// List Work Order Info
        /// </summary>
        /// <response code="200"></response>
        [Produces("application/json", "text/plain")]
        [ProducesResponseType(StatusCodes.Status200OK,
            Type = typeof(SuccessDataResult<GetWorkOrderInfoQueryDto>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResult))]
        [HttpGet("to-be-produced")]
        public async Task<IActionResult> GetWorkOrderRemainingAmount([Required] short machineId)
        {
            var getWorkOrderInfo = await Mediator.Send(new GetWorkOrderRemaningProductQuery { MachineId = machineId });
            return GetResponseOnlyResultData(getWorkOrderInfo);
        }
    }
}