using System.Threading.Tasks;
using KooliProjekt.Application.Features.Public;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace KooliProjekt.WebAPI.Controllers
{
    public class PublicController : ApiControllerBase
    {
        private readonly IMediator _mediator;

        public PublicController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("MyOperations")]
        public async Task<IActionResult> MyOperations([FromQuery] MyOperationsQuery query)
        {
            var result = await _mediator.Send(query);

            return Result(result);
        }

        [HttpDelete("DeleteMyOperation")]
        public async Task<IActionResult> DeleteMyOperation([FromQuery] DeleteMyOperationCommand command)
        {
            var result = await _mediator.Send(command);

            return Result(result);
        }
    }
}
