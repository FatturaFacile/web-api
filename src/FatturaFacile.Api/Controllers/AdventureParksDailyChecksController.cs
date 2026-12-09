// <copyright file="AdventureParksDailyChecksController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.AdventureParks;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.AdventureParks.Common;
using FatturaFacile.Application.AdventureParks.DailyChecks;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The daily opening check of the courses (UNI EN 15567-2).
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/adventure-parks/courses/daily-opening-check")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AdventureParksDailyChecksController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Gets the check of a day.</summary>
    /// <param name="date">The day, today when omitted.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The check, with empty data when the day has none.</returns>
    [HttpGet("", Name = "adventure-parks.daily-check.show")]
    [ModuleAccess(AdventureParksModule.Name)]
    [ProducesResponseType<ApiResponse<DailyCheckDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Show([FromQuery] string? date, CancellationToken cancellationToken)
    {
        var check = await mediator.Send(new GetDailyCheckQuery(date), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("adventure_parks.messages.loaded", "Park data loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(check, message));
    }

    /// <summary>Records the signed check; it fails when a point is not in order.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The check.</returns>
    [HttpPost("", Name = "adventure-parks.daily-check.store")]
    [ModuleAccess(AdventureParksModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DailyCheckDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<RecordDailyCheckCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AdventureParksPayload.DailyCheckAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var check = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("adventure_parks.messages.daily_check_recorded", "Daily opening check recorded.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(check, message));
    }
}
