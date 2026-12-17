// <copyright file="QualityMaintenanceKpisController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.QualityMaintenance.Kpis;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Quality and reliability indicators.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/qmc/kpis")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class QualityMaintenanceKpisController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "quality_maintenance";

    /// <summary>Reads the quality indicators.</summary>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpGet("qms", Name = "qmc.kpis.qms")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<QmsKpiDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Qms(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetQmsKpisQuery(Text("from"), Text("to")), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("qmc.message.kpis_qms", "Quality indicators", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Reads the maintenance indicators.</summary>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpGet("cmms", Name = "qmc.kpis.cmms")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CmmsKpiDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Cmms(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCmmsKpisQuery(Text("from"), Text("to")), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("qmc.message.kpis_cmms", "Maintenance indicators", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Reads both indicator sets with the alerts.</summary>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpGet("overview", Name = "qmc.kpis.overview")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<QmcKpiOverviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Overview(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetQmcKpiOverviewQuery(Text("from"), Text("to")), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("qmc.message.kpis_overview", "Quality and maintenance overview", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private string? Text(string key) => Request.Query[key].ToString() is { Length: > 0 } value ? value : null;
}
