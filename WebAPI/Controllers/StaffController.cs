using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using Business.Handlers.Staffs.Queries;
using Core.Utilities.Results;
using Entities.Concrete.Entrance;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Route("api/staff")]
    [ApiController]
    public class StaffController : BaseApiController
    {
        /// <summary>
        /// List Employees
        /// </summary>
        /// <response code="200"></response>
        [Produces("application/json", "text/plain")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(SuccessDataResult<List<Staff>>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResult))]
        [HttpGet]
        public async Task<IActionResult> GetStaffs([Required] string workPlace)
        {
            var getStaffs = await Mediator.Send(new GetStaffsQuery(workPlace));

            return GetResponseOnlyResultData(getStaffs);
        }
    }
}