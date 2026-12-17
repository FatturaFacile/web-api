// <copyright file="ManufacturingCostingReportsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ManufacturingCosting.Reports;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Variance analysis, statutory WIP valuation and their export.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/manufacturing/costing/reports")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ManufacturingCostingReportsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "manufacturing_costing";

    /// <summary>Reads the variance analysis.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("variance-analysis", Name = "manufacturing.costing.reports.variance")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<VarianceReport>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> VarianceAnalysis(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetVarianceAnalysisQuery(Filter()), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("manufacturingCostingApi.message.report", "Variance analysis", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Reads the statutory WIP valuation.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("wip-valuation", Name = "manufacturing.costing.reports.wip")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<WipSchedule>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> WipValuation(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetWipValuationQuery(Filter()), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("manufacturingCostingApi.message.wip", "WIP valuation", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Exports the variance analysis or the WIP schedule.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("export", Name = "manufacturing.costing.reports.export")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Export(CancellationToken cancellationToken)
    {
        var labels = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var key in CostingReportLabels.VarianceColumns.Concat(CostingReportLabels.WipColumns).Concat(CostingReportLabels.Titles).Distinct(StringComparer.Ordinal))
        {
            labels[key] = await messages.TranslateAsync($"manufacturingCostingApi.export.{key}", key, cancellationToken).ConfigureAwait(false);
        }

        var file = await mediator.Send(new ExportCostingReportQuery(Filter(), Value("dataset"), Value("format"), labels), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    private CostingReportFilter Filter() => new()
    {
        From = Value("from"),
        To = Value("to"),
        DepartmentCode = Value("department_code"),
        WorkCenterId = Value("work_center_id"),
        ItemId = Value("item_id"),
        Category = Value("category"),
        Standard = Value("standard"),
        FiscalYear = Value("fiscal_year"),
    };

    private string? Value(string name)
    {
        var value = Request.Query[name].ToString();
        return value.Length == 0 ? null : value;
    }
}
