// <copyright file="AnalyticsKpisController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Analytics;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Analytics;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Key indicators, their CSV exports and daily snapshots (module "analytics").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(AnalyticsRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AnalyticsKpisController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string CsvType = "text/csv; charset=UTF-8";

    private const string TruncatedHeader = "X-Export-Truncated";

    /// <summary>The indicators of a period; "from", "to", "compare", "source" and "kpis[]" shape it.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("kpis", Name = "analytics.kpis.index")]
    [ModuleAccess(AnalyticsRoutes.Module)]
    [ProducesResponseType<ApiResponse<KpiReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var request = ReadReport(Kpis(Request.Query));
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        var message = string.Equals(request.Source, AnalyticsVocabulary.SourceSnapshot, StringComparison.Ordinal)
            ? await MessageAsync("kpisSnapshot", "KPIs retrieved from the daily snapshots", cancellationToken).ConfigureAwait(false)
            : await MessageAsync("kpis", "KPIs retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>One indicator.</summary>
    /// <param name="kpi">The indicator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">When the indicator is unknown.</exception>
    [HttpGet("kpis/{kpi}", Name = "analytics.kpis.show")]
    [ModuleAccess(AnalyticsRoutes.Module)]
    [ProducesResponseType<ApiResponse<KpiEntryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Show(string kpi, CancellationToken cancellationToken)
    {
        if (!AnalyticsVocabulary.Kpis.Contains(kpi, StringComparer.Ordinal))
        {
            throw AnalyticsErrors.UnknownIndicator();
        }

        var request = ReadReport([kpi]);
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        var message = string.Equals(request.Source, AnalyticsVocabulary.SourceSnapshot, StringComparison.Ordinal)
            ? await MessageAsync("kpiSnapshot", "KPI retrieved from the daily snapshots", cancellationToken).ConfigureAwait(false)
            : await MessageAsync("kpi", "KPI retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result.Kpis[0], message));
    }

    /// <summary>CSV with one row per indicator.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("kpis-export", Name = "analytics.kpis.export")]
    [ModuleAccess(AnalyticsRoutes.Module)]
    [Produces("text/csv")]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Export(CancellationToken cancellationToken)
    {
        // The file is always calculated live.
        var request = ReadReport(Kpis(Request.Query)) with { Source = null };
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        return Csv(new AnalyticsExport("kpis.csv", AnalyticsCsv.Summary(result)));
    }

    /// <summary>CSV of the table behind one indicator.</summary>
    /// <param name="kpi">The indicator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("kpis/{kpi}/export", Name = "analytics.kpis.detail-export")]
    [ModuleAccess(AnalyticsRoutes.Module)]
    [Produces("text/csv")]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ExportDetail(string kpi, CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var request = new ExportKpiDetailQuery(kpi, query.ReadText("from"), query.ReadText("to"));
        return Csv(await mediator.Send(request, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>The stored daily values; "kpi", "from" and "to" filter them.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("kpi-snapshots", Name = "analytics.kpi-snapshots.index")]
    [ModuleAccess(AnalyticsRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<KpiSnapshotDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Snapshots(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var request = new ListKpiSnapshotsQuery(query.ReadText("kpi"), query.ReadText("from"), query.ReadText("to"));
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("snapshots", "KPI snapshots retrieved", cancellationToken).ConfigureAwait(false)));
    }

    private static List<string> Kpis(IQueryCollection query) =>
        [.. query["kpis[]"].Concat(query["kpis"]).Where(v => !string.IsNullOrEmpty(v)).Select(v => v!).Distinct(StringComparer.Ordinal)];

    private KpiReportQuery ReadReport(IReadOnlyList<string> kpis)
    {
        var query = new QueryReader(Request.Query);
        return new KpiReportQuery(query.ReadText("from"), query.ReadText("to"), query.ReadText("compare"), query.ReadText("source"), kpis);
    }

    private FileContentResult Csv(AnalyticsExport export)
    {
        Response.Headers[TruncatedHeader] = export.Truncated ? "true" : "false";
        return File(export.Content.ToArray(), CsvType, export.FileName);
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync(AnalyticsRoutes.Messages + key, fallback, cancellationToken);
}
