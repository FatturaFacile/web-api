// <copyright file="PayrollReportsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.PayrollManagement;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The reports of the payroll module, built from the payslips of the closed runs.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/payroll/reports")]
[Produces("application/json")]
public sealed class PayrollReportsController(ISender mediator, ResourceMessages messages) : PayrollResponseController(messages)
{
    private const string Module = "payroll";

    /// <summary>Reports the labour cost of a year or a month (year is required, month is optional, group_by is department or site).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("labour-cost", Name = "payroll.reports.labour-cost")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<PayrollLabourCostDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> LabourCost(CancellationToken cancellationToken)
    {
        var reader = new QueryReader(Request.Query);
        var query = new GetLabourCostReportQuery(reader.ReadInt("year"), reader.ReadInt("month"), reader.ReadText("group_by"));
        return await LoadedAsync(await mediator.Send(query, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Summarizes a year of payroll per employee (year is required, version is 5.0 or 6.0). Send "Accept: text/csv" or format=csv to download a CSV file.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("year-end", Name = "payroll.reports.year-end")]
    [ModuleAccess(Module)]
    [Produces("application/json", "text/csv")]
    [ProducesResponseType<ApiResponse<PayrollYearEndDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> YearEnd(CancellationToken cancellationToken)
    {
        var reader = new QueryReader(Request.Query);
        var year = reader.ReadInt("year");
        var version = reader.ReadText("version");
        if (WantsCsv(reader))
        {
            var file = await mediator.Send(new ExportYearEndReportQuery(year, version), cancellationToken).ConfigureAwait(false);
            return File(file.Content.ToArray(), file.ContentType, file.FileName);
        }

        return await LoadedAsync(await mediator.Send(new GetYearEndReportQuery(year, version), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    private bool WantsCsv(QueryReader reader) =>
        string.Equals(reader.ReadText("format"), "csv", StringComparison.OrdinalIgnoreCase)
        || Request.Headers.Accept.Any(value => value?.Contains("text/csv", StringComparison.OrdinalIgnoreCase) == true);
}
