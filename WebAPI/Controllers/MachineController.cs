using System.Collections.Generic;
using System.Threading.Tasks;
using Business.Handlers.Machines.Queries;
using Core.Utilities.Results;
using Entities.Concrete.Entrance;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Route("api/machine")]
    [ApiController]
    public class MachineController : BaseApiController
    {
        /// <summary>
        /// List Machines
        /// </summary>
        /// <response code="200"></response>
        [Produces("application/json", "text/plain")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(SuccessDataResult<List<Machine>>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResult))]
        [HttpGet]
        public async Task<IActionResult> GetMachines()
        {
            var getMachines = await Mediator.Send(new GetMachinesQuery());
            return GetResponseOnlyResultData(getMachines);
        }
    }
}