// <copyright file="TaxController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Invoicing;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sales.Tax;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The Italian fiscal preview and tax reports (module "invoicing").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/tax")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class TaxController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module of the endpoints.</summary>
    public const string Module = "invoicing";

    private const string CsvContentType = "text/csv; charset=UTF-8";

    /// <summary>The ENASARCO status of a year towards one principal ("contact_id", "year").</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The status.</returns>
    [HttpGet("enasarco/status", Name = "tax.enasarco.status")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<TaxEnasarcoStatusDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> EnasarcoStatus(CancellationToken cancellationToken)
    {
        var reader = new LedgerQueryReader(Request.Query);
        var query = new GetTaxEnasarcoStatusQuery(reader.ReadGuid("contact_id"), reader.ReadInt("year"));
        reader.ThrowIfInvalid();
        var status = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("tax.messages.enasarco_status", "ENASARCO status retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(status, message));
    }

    /// <summary>Computes the fiscal figures of an unsaved invoice.</summary>
    /// <param name="body">The invoice.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The figures.</returns>
    [HttpPost("preview", Name = "tax.preview")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FiscalPreviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Preview([FromBody] JsonElement body, [FromServices] IValidator<PreviewItalianFiscalQuery> validator, CancellationToken cancellationToken)
    {
        var query = await FiscalPreviewPayload.ReadAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var preview = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("tax.messages.preview", "Fiscal preview calculated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(preview, message));
    }

    /// <summary>The virtual stamp duty of a quarter ("year", "quarter", "format" json or csv).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report or the CSV file.</returns>
    [HttpGet("stamp-duty/quarterly", Name = "tax.stamp-duty.quarterly")]
    [ModuleAccess(Module)]
    [Produces("application/json", "text/csv", "application/problem+json")]
    [ProducesResponseType<ApiResponse<StampDutyReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StampDuty(CancellationToken cancellationToken)
    {
        var reader = new LedgerQueryReader(Request.Query);
        var query = new GetStampDutyQuarterlyReportQuery(reader.ReadInt("year"), reader.ReadInt("quarter"), reader.ReadString("format"));
        reader.ThrowIfInvalid();
        var report = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (string.Equals(query.Format, "csv", StringComparison.Ordinal))
        {
            return File(TaxReportCsvWriter.Write(report), CsvContentType, string.Create(CultureInfo.InvariantCulture, $"stamp-duty-{report.Year}-Q{report.Quarter}.csv"));
        }

        var message = await messages.TranslateAsync("tax.messages.stamp_duty_report", "Stamp duty report retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(report, message));
    }

    /// <summary>The withholdings of the supplier invoices paid in a year ("year", "format" json or csv).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report or the CSV file.</returns>
    [HttpGet("withholdings/report", Name = "tax.withholdings.report")]
    [ModuleAccess(Module)]
    [Produces("application/json", "text/csv", "application/problem+json")]
    [ProducesResponseType<ApiResponse<TaxWithholdingReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Withholdings(CancellationToken cancellationToken)
    {
        var reader = new LedgerQueryReader(Request.Query);
        var query = new GetTaxWithholdingReportQuery(reader.ReadInt("year"), reader.ReadString("format"));
        reader.ThrowIfInvalid();
        var report = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (string.Equals(query.Format, "csv", StringComparison.Ordinal))
        {
            return File(TaxReportCsvWriter.Write(report), CsvContentType, string.Create(CultureInfo.InvariantCulture, $"withholdings-{report.Year}.csv"));
        }

        var message = await messages.TranslateAsync("tax.messages.withholding_report", "Withholding report retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(report, message));
    }
}
