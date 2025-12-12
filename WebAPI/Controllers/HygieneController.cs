using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using Business.Handlers.Answers.Commands;
using Business.Handlers.Hygiene.Questions.Queries;
using Core.Utilities.Results;
using Entities.Concrete.Hygiene;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Route("api/hygiene")]
    [ApiController]
    public class HygieneController : BaseApiController
    {
        /// <summary>
        /// Create Answers
        /// </summary>
        /// <response code="200"></response>
        [Produces("application/json", "text/plain")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(SuccessResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResult))]
        [HttpPost]
        public async Task<IActionResult> PostAnswers(CreateAnswersCommand req)
        {
            var answers = await Mediator.Send(req);
            return GetResponseOnlyResult(answers);
        }

        /// <summary>
        /// Questions
        /// </summary>
        /// <response code="200"></response>
        [Produces("application/json", "text/plain")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<Question>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResult))]
        [HttpGet]
        public async Task<IActionResult> GetQuestions([Required] int workPlace)
        {
            var questions = await Mediator.Send(new GetQuestionsQuery(workPlace));

            return GetResponseOnlyResultData(questions);
        }
    }
}