using System.ComponentModel.DataAnnotations;
using Lesson_91.Core.Application.Abstractions;
using Lesson_91.Web.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Lesson_91.Web.Controllers;

[ApiController]
[Route("sessions")]
[DomainExceptionFilter]
public sealed class SessionsController(ISeatService seatService) : ControllerBase
{
    [HttpPut("{sessionId:int}/places/{placeId:int}/book")]
    public async Task<IActionResult> BookSeat(
        int sessionId,
        int placeId,
        [FromQuery] [Required] int clientId,
        CancellationToken token = default)
    {
        await seatService.BookSeatAsync(sessionId, placeId, clientId, token);
        return Ok();
    }

    [HttpPut("{sessionId:int}/places/{placeId:int}/buy")]
    public async Task<IActionResult> BuySeat(
        int sessionId,
        int placeId,
        [FromQuery] [Required] int clientId,
        CancellationToken token = default)
    {
        await seatService.BuySeatAsync(sessionId, placeId, clientId, token);
        return Ok();
    }
}
