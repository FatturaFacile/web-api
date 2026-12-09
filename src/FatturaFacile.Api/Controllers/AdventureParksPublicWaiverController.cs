// <copyright file="AdventureParksPublicWaiverController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.AdventureParks;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.AdventureParks.Waivers;
using FatturaFacile.Application.Responses;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The public waiver of a booking: no sign-in, the unguessable token of the booking link is the credential and selects the company.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/adventure-parks/public")]
[Produces("application/json")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitingSettings.ParkWaiverPolicy)]
public sealed class AdventureParksPublicWaiverController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Recommends the harness size for a height and a weight.</summary>
    /// <param name="heightCm">The height in centimetres.</param>
    /// <param name="weightKg">The weight in kilograms.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The size.</returns>
    [HttpGet("size-recommendation", Name = "adventure-parks.public.size-recommendation")]
    [ProducesResponseType<ApiResponse<SizeRecommendationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Recommendation(
        [FromQuery(Name = "height_cm")] string? heightCm,
        [FromQuery(Name = "weight_kg")] string? weightKg,
        CancellationToken cancellationToken)
    {
        var size = await mediator.Send(new GetSizeRecommendationQuery(heightCm, weightKg), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("adventure_parks.messages.loaded", "Park data loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(size, message));
    }

    /// <summary>Opens the waiver page of a booking: the legal text from the database, the size table and the QR payload.</summary>
    /// <param name="token">The public token of the booking link.</param>
    /// <param name="locale">The language of the legal text.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page.</returns>
    [HttpGet("waiver/{token}", Name = "adventure-parks.public.waiver.show")]
    [ProducesResponseType<ApiResponse<WaiverPageDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Show(string token, [FromQuery] string? locale, CancellationToken cancellationToken)
    {
        var page = await mediator.Send(new GetWaiverPageQuery(token, locale), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("adventure_parks.messages.loaded", "Park data loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(page, message));
    }

    /// <summary>Signs the waiver for the signer and the minors.</summary>
    /// <param name="token">The public token of the booking link.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The participants with their harness size.</returns>
    [HttpPost("waiver/{token}/sign", Name = "adventure-parks.public.waiver.sign")]
    [ProducesResponseType<ApiResponse<SignedWaiverDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Sign(string token, [FromBody] JsonElement body, [FromServices] IValidator<SignWaiverCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WaiverPayload.SignAsync(
            token,
            body,
            HttpContext.Connection.RemoteIpAddress?.ToString(),
            Request.Headers.UserAgent.ToString(),
            validator,
            cancellationToken).ConfigureAwait(false);
        var signed = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("adventure_parks.messages.waiver_signed", "Waiver signed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(signed, message));
    }
}
