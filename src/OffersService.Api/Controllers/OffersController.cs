using OffersService.Application.Commands;
using OffersService.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace OffersService.Api.Controllers;

[ApiController]
[Route("offers")]
public class OffersController(IMediator mediator) : ControllerBase
{
    [HttpPost("generate")]
    public async Task<IActionResult> Generate([FromBody] GenerateOfferCommand command, CancellationToken ct)
    {
        var result = await mediator.Send(command, ct);
        return Ok(new { data = result });
    }

    [HttpGet("{applicationId:guid}")]
    public async Task<IActionResult> Get(Guid applicationId, CancellationToken ct)
    {
        var result = await mediator.Send(new GetOfferQuery(applicationId), ct);
        return Ok(new { data = result });
    }

    [HttpPost("accept")]
    public async Task<IActionResult> Accept([FromBody] AcceptOfferCommand command, CancellationToken ct)
    {
        var result = await mediator.Send(command, ct);
        return Ok(new { data = result });
    }

    [HttpPost("cancel")]
    public async Task<IActionResult> Cancel([FromBody] CancelOfferCommand command, CancellationToken ct)
    {
        var result = await mediator.Send(command, ct);
        return Ok(new { data = result });
    }

    [HttpPost("decline")]
    public async Task<IActionResult> Decline([FromBody] DeclineOfferCommand command, CancellationToken ct)
    {
        var result = await mediator.Send(command, ct);
        return Ok(new { data = result });
    }
}
