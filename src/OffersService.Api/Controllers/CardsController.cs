using OffersService.Application.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace OffersService.Api.Controllers;

[ApiController]
[Route("cards")]
public class CardsController(IMediator mediator) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterCardCommand command, CancellationToken ct)
    {
        var result = await mediator.Send(command, ct);
        return Ok(new { data = result });
    }
}
