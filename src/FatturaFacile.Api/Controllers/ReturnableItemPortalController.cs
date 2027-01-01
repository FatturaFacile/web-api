// <copyright file="ReturnableItemPortalController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.ReturnableItems;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>The account-less statement portal of customers and carriers, rate limited per address.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/public/rti-portal")]
[Produces("application/json")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitingSettings.RfqPortalPolicy)]
public sealed class ReturnableItemPortalController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The texts of the portal.</summary>
    /// <param name="locale">Language of the texts; the request culture by default.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the response envelope.</returns>
    [HttpGet("dictionary", Name = "rti.portal.dictionary")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Dictionary([FromQuery] string? locale, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetRtiPortalDictionaryQuery(locale ?? CultureInfo.CurrentUICulture.Name), cancellationToken).ConfigureAwait(false)));

    /// <summary>The statement behind a link.</summary>
    /// <param name="token">Token of the mailed portal link.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the response envelope.</returns>
    [HttpGet("{token}", Name = "rti.portal.statement")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Statement(string token, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetRtiPortalStatementQuery(token), cancellationToken).ConfigureAwait(false)));

    /// <summary>The pickup requests behind a link.</summary>
    /// <param name="token">Token of the mailed portal link.</param>
    /// <param name="page">Page number, from 1.</param>
    /// <param name="perPage">Rows per page, 25 by default and at most 200.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the response envelope.</returns>
    [HttpGet("{token}/pickup-requests", Name = "rti.portal.pickups")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Pickups(string token, [FromQuery] int? page, [FromQuery(Name = "per_page")] int? perPage, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Paged(await mediator.Send(new ListRtiPortalPickupsQuery(token, page ?? 1, perPage ?? 25), cancellationToken).ConfigureAwait(false)));

    /// <summary>Asks for a pickup.</summary>
    /// <param name="token">Token of the mailed portal link.</param>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the response envelope.</returns>
    [HttpPost("{token}/pickup-requests", Name = "rti.portal.pickups.store")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> RequestPickup(string token, [FromBody] RtiPickupInput input, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new CreateRtiPortalPickupCommand(token, input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("RTI.MSG.pickup_saved", "Operation successful", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(data, message));
    }
}
