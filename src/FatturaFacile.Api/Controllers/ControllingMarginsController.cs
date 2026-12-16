// <copyright file="ControllingMarginsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Controlling;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Controlling.Margins;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The multidimensional margin control, module "controlling": summary, explorer with drill-down, cross-tab, Pareto and export. All
/// take "date_from", "date_to", "margin_tier" and the fact filters.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/analytics/margins")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ControllingMarginsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "controlling";

    /// <summary>Totals the period and, with "compare_mode", the differences with the baseline.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("summary", Name = "analytics.margins.summary")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<MarginSummaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Summary(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetMarginSummaryQuery(ControllingAnalysisPayload.Margins(Request.Query)), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("controllingApi.message.margin_summary", "Margin summary", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Gives a page of the rows of "group_by", after "drill_path".</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("explore", Name = "analytics.margins.explore")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<MarginExploreDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Explore(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ExploreMarginsQuery(ControllingAnalysisPayload.Margins(Request.Query)), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("controllingApi.message.margins", "Margins", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Crosses "row_dimension" and "col_dimension" on "measure".</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("matrix", Name = "analytics.margins.matrix")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<MarginMatrixDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Matrix(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetMarginMatrixQuery(ControllingAnalysisPayload.Margins(Request.Query)), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("controllingApi.message.margin_matrix", "Margin matrix", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Gives the ABC classification of "group_by" and the values that erode the margin.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("pareto", Name = "analytics.margins.pareto")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<MarginParetoDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Pareto(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetMarginParetoQuery(ControllingAnalysisPayload.Margins(Request.Query)), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("controllingApi.message.margin_pareto", "Margin Pareto analysis", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Downloads the explorer rows as "format" csv (the default) or xlsx.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("export", Name = "analytics.margins.export")]
    [ModuleAccess(Module)]
    [Produces("text/csv", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "application/problem+json")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Export(CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new ExportMarginsQuery(ControllingAnalysisPayload.Margins(Request.Query)), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }
}
