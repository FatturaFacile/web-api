// <copyright file="AdventureParksLookupsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.AdventureParks.Common;
using FatturaFacile.Application.AdventureParks.Lookups;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The lookups of the park screens.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/adventure-parks/lookups")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AdventureParksLookupsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Gets enumerations, size table, park configuration, workshops, checklist keys and waiver versions.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lookups.</returns>
    [HttpGet("", Name = "adventure-parks.lookups")]
    [ModuleAccess(AdventureParksModule.Name)]
    [ProducesResponseType<ApiResponse<LookupsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var lookups = await mediator.Send(new GetLookupsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("adventure_parks.messages.loaded", "Park data loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(lookups, message));
    }
}
