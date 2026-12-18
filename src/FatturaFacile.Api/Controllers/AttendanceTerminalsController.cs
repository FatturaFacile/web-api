// <copyright file="AttendanceTerminalsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Attendance;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Attendance;
using FatturaFacile.Application.Responses;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The endpoints of the kiosk tablets and of the external hardware badge terminals. They carry no user: the terminal proves itself with the
/// token of its site in the "X-Terminal-Token" header ("&lt;site id&gt;.&lt;secret&gt;", issued by the personnel office), which also fixes the
/// company. The position of a swipe is the site itself.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/attendance")]
[Produces("application/json")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitingSettings.AttendanceTerminalPolicy)]
public sealed class AttendanceTerminalsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string TokenHeader = "X-Terminal-Token";
    private const int MaximumBodyBytes = 1024 * 1024;

    /// <summary>Ingests a batch of swipes from a hardware terminal (up to 500, idempotent by external_id); each swipe is accepted, a duplicate or rejected with a code.</summary>
    /// <param name="token">The token of the terminal.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response with the outcome of each swipe.</returns>
    [HttpPost("terminals/events", Name = "attendance.terminals.events")]
    [RequestSizeLimit(MaximumBodyBytes)]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "The token of the site is the credential; no cookie session is involved.")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AttTerminalResultDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Events([FromHeader(Name = TokenHeader)] string? token, [FromBody] JsonElement body, [FromServices] IValidator<IngestTerminalEventsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AttendanceOfficePayload.EventsAsync(token, body, validator, cancellationToken).ConfigureAwait(false);
        var batch = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("att.message.terminal_processed", "Swipes processed", cancellationToken).ConfigureAwait(false);
        var meta = new Dictionary<string, object?>(StringComparer.Ordinal) { ["accepted"] = batch.Accepted, ["duplicates"] = batch.Duplicates, ["rejected"] = batch.Rejected };
        return Ok(ApiResponse.Success(batch.Results, message, meta));
    }

    /// <summary>One swipe at a department kiosk (badge, QR or NFC payload); the punch is optional and the instant is the server time.</summary>
    /// <param name="token">The token of the kiosk.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response with the outcome of the swipe.</returns>
    [HttpPost("kiosk/clock", Name = "attendance.kiosk.clock")]
    [RequestSizeLimit(MaximumBodyBytes)]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "The token of the site is the credential; no cookie session is involved.")]
    [ProducesResponseType<ApiResponse<AttTerminalResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Kiosk([FromHeader(Name = TokenHeader)] string? token, [FromBody] JsonElement body, [FromServices] IValidator<KioskClockCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AttendanceOfficePayload.KioskAsync(token, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var key = string.Equals(result.Status, AttendanceTerminals.Duplicate, StringComparison.Ordinal) ? "att.message.clock_duplicate" : "att.message.clock_recorded";
        var message = await messages.TranslateAsync(key, "Punch recorded", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
