// <copyright file="AdventureParksDashboardController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.AdventureParks.Common;
using FatturaFacile.Application.AdventureParks.Dashboard;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The dashboard of a day of the park.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/adventure-parks/dashboard")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AdventureParksDashboardController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Gets the slots, the visitors on the course, the tickets and the alerts of a day.</summary>
    /// <param name="date">The day as "yyyy-MM-dd", today when empty.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dashboard.</returns>
    [HttpGet("", Name = "adventure-parks.dashboard")]
    [ModuleAccess(AdventureParksModule.Name)]
    [ProducesResponseType<ApiResponse<DashboardDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index([FromQuery] string? date, CancellationToken cancellationToken)
    {
        var dashboard = await mediator.Send(new GetDashboardQuery(date), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("adventure_parks.messages.loaded", "Park data loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(dashboard, message));
    }
}
