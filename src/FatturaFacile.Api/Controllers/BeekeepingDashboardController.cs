// <copyright file="BeekeepingDashboardController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Beekeeping;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The overview figures and the map of the apiaries.
/// </summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/beekeeping")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class BeekeepingDashboardController(ISender mediator) : ControllerBase
{
    private const string Module = BeekeepingApiariesController.Module;

    /// <summary>Returns the overview figures.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("dashboard", Name = "beekeeping.dashboard")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<BeekeepingDashboardDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Dashboard(CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetBeekeepingDashboardQuery(), cancellationToken).ConfigureAwait(false)));

    /// <summary>Returns the apiary pins, foraging circles and overlaps.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("map", Name = "beekeeping.map")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ApiaryMapDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Map(CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetApiaryMapQuery(), cancellationToken).ConfigureAwait(false)));
}
