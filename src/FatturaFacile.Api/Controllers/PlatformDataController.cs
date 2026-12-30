// <copyright file="PlatformDataController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.PlatformScalability;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.PlatformScalability;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Server side datasets, plan limits and dashboard figures of the tenant.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(PlatformScaleRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class PlatformDataController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the datasets the user can read.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The datasets and formats.</returns>
    [HttpGet("data-sources", Name = "platform.data.sources")]
    [ModuleAccess(PlatformScaleRoutes.Module)]
    [ProducesResponseType<ApiResponse<DataSourcesDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Sources(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListDataSourcesQuery(), cancellationToken).ConfigureAwait(false);
        return await OkAsync(result, "scalability.messages.sources_loaded", "Datasets retrieved successfully.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Pages a dataset.</summary>
    /// <param name="resource">The dataset.</param>
    /// <param name="page">The page.</param>
    /// <param name="perPage">The page size.</param>
    /// <param name="pagination">"offset" or "cursor" (creation order).</param>
    /// <param name="cursor">The cursor.</param>
    /// <param name="total">"false" or "0" skips counting.</param>
    /// <param name="sort">The sort column.</param>
    /// <param name="direction">"asc" or "desc".</param>
    /// <param name="search">The free text.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rows and pagination.</returns>
    [HttpGet("data/{resource}", Name = "platform.data.index")]
    [ModuleAccess(PlatformScaleRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<IReadOnlyDictionary<string, object>>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "Query string of the data tables.")]
    public async Task<IActionResult> Data(
        string resource,
        [FromQuery] int? page,
        [FromQuery(Name = "per_page")] int? perPage,
        [FromQuery] string? pagination,
        [FromQuery] string? cursor,
        [FromQuery] string? total,
        [FromQuery] string? sort,
        [FromQuery] string? direction,
        [FromQuery] string? search,
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        CancellationToken cancellationToken)
    {
        var filter = PlatformFilterReader.Read(Request.Query, search, from, to);
        var count = total is null ? (bool?)null : !string.Equals(total, "0", StringComparison.Ordinal) && !string.Equals(total, "false", StringComparison.OrdinalIgnoreCase);
        var result = await mediator.Send(new ListDataQuery(resource, filter, page, perPage, pagination, cursor, count, sort, direction), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("scalability.messages.data_loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result.Items, message, result.Meta));
    }

    /// <summary>Streams a dataset as csv, json, ndjson or xml.</summary>
    /// <param name="resource">The dataset.</param>
    /// <param name="format">The format, csv by default.</param>
    /// <param name="search">The free text.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("data/{resource}/stream", Name = "platform.data.stream")]
    [ModuleAccess(PlatformScaleRoutes.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Stream(string resource, [FromQuery] string? format, [FromQuery] string? search, [FromQuery] DateOnly? from, [FromQuery] DateOnly? to, CancellationToken cancellationToken)
    {
        var filter = PlatformFilterReader.Read(Request.Query, search, from, to);
        var result = await mediator.Send(new StreamDataQuery(resource, filter, format), cancellationToken).ConfigureAwait(false);
        return new PlatformStreamResult(result);
    }

    /// <summary>Reads the limits of the plan and the usage.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The limits.</returns>
    [HttpGet("limits", Name = "platform.limits")]
    [ModuleAccess(PlatformScaleRoutes.Module)]
    [ProducesResponseType<ApiResponse<PlanLimitsDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Limits(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetPlanLimitsQuery(), cancellationToken).ConfigureAwait(false);
        return await OkAsync(result, "scalability.messages.limits_loaded", "Limits retrieved successfully.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Reads the figures of the tenant.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The figures.</returns>
    [HttpGet("dashboard-kpis", Name = "platform.kpis")]
    [ModuleAccess(PlatformScaleRoutes.Module)]
    [ProducesResponseType<ApiResponse<DashboardKpisDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Kpis(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetDashboardKpisQuery(), cancellationToken).ConfigureAwait(false);
        return await OkAsync(result, "scalability.messages.kpis_loaded", "Figures retrieved successfully.", cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> OkAsync<T>(T data, string key, string fallback, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, message));
    }
}
