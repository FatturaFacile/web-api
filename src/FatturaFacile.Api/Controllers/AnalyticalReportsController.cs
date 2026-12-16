// <copyright file="AnalyticalReportsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using Asp.Versioning;
using FatturaFacile.Api.AnalyticalAccounting;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.AnalyticalAccounting.Reports;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The contribution margin income statement and the direct-versus-apportioned comparison of the analytical accounting (Mod 018), as JSON or CSV, module "analytical_accounting".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/analytical/reports")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AnalyticalReportsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = AnalyticalCentersController.Module;
    private const string CsvType = "text/csv; charset=UTF-8";

    /// <summary>
    /// Builds the multi-level contribution margin income statement of the management ledger; filters "from", "to", "cost_center_id",
    /// "profit_center_id", "project_id", "product_line_id", "include_descendants", "group_by" (cost_center, profit_center, project or
    /// product_line) and "format" (json or csv).
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report as JSON, or a CSV file.</returns>
    [HttpGet("contribution-margin", Name = "analytical.reports.contribution-margin")]
    [ModuleAccess(Module)]
    [Produces("application/json", "text/csv")]
    [ProducesResponseType<ApiResponse<ContributionMarginReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ContributionMargin(CancellationToken cancellationToken)
    {
        var filter = AnalyticalRunPayload.Report(Request.Query);
        var report = await mediator.Send(new ContributionMarginQuery(filter), cancellationToken).ConfigureAwait(false);
        if (IsCsv(filter))
        {
            return File(Encoding.UTF8.GetBytes(ReportCsv.ContributionMargin(report)), CsvType, ReportCsv.MarginFileName);
        }

        var message = await messages.TranslateAsync("analyticalApi.message.contribution_margin", "Contribution margin", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(report, message));
    }

    /// <summary>
    /// Compares, per center, the direct cost with what the step-down cycles moved in and out; filters "from", "to", "center_id",
    /// "include_descendants" and "format" (json or csv).
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report as JSON, or a CSV file.</returns>
    [HttpGet("direct-vs-apportioned", Name = "analytical.reports.direct-vs-apportioned")]
    [ModuleAccess(Module)]
    [Produces("application/json", "text/csv")]
    [ProducesResponseType<ApiResponse<DirectVsApportionedReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> DirectVsApportioned(CancellationToken cancellationToken)
    {
        var filter = AnalyticalRunPayload.Report(Request.Query);
        var report = await mediator.Send(new DirectVsApportionedQuery(filter), cancellationToken).ConfigureAwait(false);
        if (IsCsv(filter))
        {
            return File(Encoding.UTF8.GetBytes(ReportCsv.DirectVsApportioned(report)), CsvType, ReportCsv.ComparisonFileName);
        }

        var message = await messages.TranslateAsync("analyticalApi.message.direct_vs_apportioned", "Direct versus apportioned cost", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(report, message));
    }

    private static bool IsCsv(ReportFilter filter) => string.Equals(filter.Format, "csv", StringComparison.Ordinal);
}
