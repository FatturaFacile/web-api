// <copyright file="DockSchedulingPublicController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.DockScheduling;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>The anonymous carrier self-booking portal, gate kiosk and public dictionary.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/public")]
[Produces("application/json")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitingSettings.DockPublicPolicy)]
public sealed class DockSchedulingPublicController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Dictionary.</summary>
    /// <param name="locale">The locale.</param>
    /// <param name="scope">The scope.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("dock-scheduling/dictionary", Name = "dock-scheduling.public.dictionary")]
    public async Task<IActionResult> Dictionary([FromQuery] string? locale, [FromQuery] string? scope, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetDockDictionaryQuery(locale, scope), cancellationToken).ConfigureAwait(false)));

    /// <summary>Booking.</summary>
    /// <param name="token">The token.</param>
    /// <param name="date">The date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("dock-booking/{token}", Name = "dock-scheduling.public.booking.show")]
    public async Task<IActionResult> Booking(string token, [FromQuery] string? date, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetCarrierBookingQuery(token, date), cancellationToken).ConfigureAwait(false)));

    /// <summary>Confirm.</summary>
    /// <param name="token">The token.</param>
    /// <param name="input">The input.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("dock-booking/{token}/confirm", Name = "dock-scheduling.public.booking.confirm")]
    public async Task<IActionResult> Confirm(string token, [FromBody] CarrierConfirmationInput input, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new ConfirmCarrierBookingCommand(token, input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("DOCK_SCHEDULING.MSG.BOOKING_CONFIRMED", "Operation successful", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, message));
    }

    /// <summary>Pass.</summary>
    /// <param name="token">The token.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("dock-booking/{token}/pass", Name = "dock-scheduling.public.booking.pass")]
    public async Task<IActionResult> Pass(string token, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetCarrierPassQuery(token), cancellationToken).ConfigureAwait(false)));

    /// <summary>Lookup.</summary>
    /// <param name="query">The query.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("dock-kiosk/lookup", Name = "dock-scheduling.public.kiosk.lookup")]
    public async Task<IActionResult> Lookup([FromBody] LookupKioskBookingQuery query, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(query, cancellationToken).ConfigureAwait(false)));

    /// <summary>Check in.</summary>
    /// <param name="input">The input.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("dock-kiosk/check-in", Name = "dock-scheduling.public.kiosk.check-in")]
    public async Task<IActionResult> CheckIn([FromBody] KioskCheckInInput input, CancellationToken cancellationToken)
    {
        var command = new CheckInKioskCommand(input, HttpContext.Connection.RemoteIpAddress?.ToString());
        var data = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, data.Message));
    }
}
