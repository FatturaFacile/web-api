// <copyright file="CmmsReportsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Cmms.Reports;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Reliability and cost reports of the maintenance.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/cmms")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CmmsReportsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "cmms";

    /// <summary>Reads the KPI dashboard.</summary>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpGet("reports/dashboard", Name = "cmms.reports.dashboard")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CmmsDashboardDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Dashboard(CancellationToken cancellationToken) =>
        SendAsync(new GetCmmsDashboardQuery(Scope()), cancellationToken);

    /// <summary>Reads MTBF, MTTR and availability per asset.</summary>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpGet("reports/reliability", Name = "cmms.reports.reliability")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CmmsAssetReliabilityDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Reliability(CancellationToken cancellationToken) =>
        SendAsync(new GetCmmsReliabilityQuery(Scope(), Text("asset_level")), cancellationToken);

    /// <summary>Reads the failure Pareto.</summary>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpGet("reports/pareto", Name = "cmms.reports.pareto")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CmmsParetoRowDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Pareto(CancellationToken cancellationToken) =>
        SendAsync(new GetCmmsParetoQuery(Scope(), Text("by")), cancellationToken);

    /// <summary>Reads the costs by asset and by month.</summary>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpGet("reports/costs", Name = "cmms.reports.costs")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CmmsCostReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Costs(CancellationToken cancellationToken) =>
        SendAsync(new GetCmmsCostsQuery(Scope()), cancellationToken);

    /// <summary>Reads the maintenance summary of an asset.</summary>
    /// <param name="id">The asset.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpGet("assets/{id:guid}/summary", Name = "cmms.assets.summary")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CmmsAssetSummaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Summary(Guid id, CancellationToken cancellationToken) =>
        SendAsync(new GetCmmsAssetSummaryQuery(id, Scope()), cancellationToken);

    private async Task<IActionResult> SendAsync<T>(IRequest<T> query, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("cmms.message.report", "Report", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private CmmsReportScope Scope() => new(Text("from"), Text("to"), Text("asset_id"));

    private string? Text(string key) => Request.Query[key].ToString() is { Length: > 0 } value ? value : null;
}
