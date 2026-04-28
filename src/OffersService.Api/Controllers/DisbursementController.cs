using OffersService.Application.Commands;
using OffersService.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace OffersService.Api.Controllers;

[ApiController]
[Route("disbursements")]
public class DisbursementController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Disburse([FromBody] DisburseCommand command, CancellationToken ct)
    {
        var result = await mediator.Send(command, ct);
        return Ok(new { data = result });
    }

    [HttpGet("{applicationId:guid}")]
    public async Task<IActionResult> Get(Guid applicationId, CancellationToken ct)
    {
        var result = await mediator.Send(new GetDisbursementQuery(applicationId), ct);
        return Ok(new { data = result });
    }
}
