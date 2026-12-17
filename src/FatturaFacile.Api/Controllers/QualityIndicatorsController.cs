// <copyright file="QualityIndicatorsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Quality.Kpis;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Quality indicators and dashboard.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/quality")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class QualityIndicatorsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "quality";

    /// <summary>Shows the quality indicators.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("kpis", Name = "quality.kpis")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<QualityKpisDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Kpis(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetQualityKpisQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("quality.message.kpis", "Quality indicators", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Shows the quality and maintenance dashboard.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("area10/dashboard", Name = "quality.area10.dashboard")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<Area10DashboardDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Dashboard(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetArea10DashboardQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("quality.message.dashboard", "Quality and maintenance dashboard", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
