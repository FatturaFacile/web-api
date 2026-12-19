// <copyright file="PayrollExportsController.cs" company="Fattura Facile">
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

/// <summary>
/// The declarations to the authorities and the exchange files of the payroll module, built from the payslips of the final runs.
/// The layouts belong to this application: they are not the certified Swissdec or Italian schemas. Needs "payroll.read".
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/payroll/exports")]
[Produces("application/json")]
public sealed class PayrollExportsController(ISender mediator, ResourceMessages messages) : PayrollResponseController(messages)
{
    private const string Module = "payroll";

    /// <summary>Builds the data of the annual tax certificate (year is required, version is 5.0 or 6.0).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("cu", Name = "payroll.exports.cu")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<PayrollFilingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> TaxCertificate(CancellationToken cancellationToken)
    {
        var reader = new QueryReader(Request.Query);
        return await LoadedAsync(await mediator.Send(new GetTaxCertificateQuery(reader.ReadInt("year"), reader.ReadText("version")), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Builds the F24 payment form of the withholding tax of a month (year and month are required).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("f24", Name = "payroll.exports.f24")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<PayrollFilingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> F24(CancellationToken cancellationToken)
    {
        var reader = new QueryReader(Request.Query);
        return await LoadedAsync(await mediator.Send(new GetPayrollF24Query(reader.ReadInt("year"), reader.ReadInt("month")), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Downloads the data exchanged with the Italian authorities about the frontier workers as a CSV file (year is required).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The CSV file.</returns>
    [HttpGet("frontier-exchange", Name = "payroll.exports.frontier-exchange")]
    [ModuleAccess(Module)]
    [Produces("text/csv")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> FrontierExchange(CancellationToken cancellationToken)
    {
        var reader = new QueryReader(Request.Query);
        return Download(await mediator.Send(new ExportFrontierExchangeQuery(reader.ReadInt("year"), reader.ReadText("version")), cancellationToken).ConfigureAwait(false));
    }

    /// <summary>Downloads the report for the joint commission of a construction agreement as a CSV file (agreement_code and accounting_year are required).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The CSV file.</returns>
    [HttpGet("joint-commission-report", Name = "payroll.exports.joint-commission-report")]
    [ModuleAccess(Module)]
    [Produces("text/csv")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> JointCommissionReport(CancellationToken cancellationToken)
    {
        var reader = new QueryReader(Request.Query);
        var fields = new ConstructionReportFields(reader.ReadText("agreement_code"), reader.ReadInt("accounting_year"), reader.ReadGuid("employee_id"));
        return Download(await mediator.Send(new ExportJointCommissionReportQuery(fields), cancellationToken).ConfigureAwait(false));
    }

    /// <summary>Downloads the yearly salary declaration as an XML file (year is required, version is 5.0 or 6.0).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The XML file.</returns>
    [HttpGet("salary-declaration", Name = "payroll.exports.salary-declaration")]
    [ModuleAccess(Module)]
    [Produces("application/xml")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SalaryDeclaration(CancellationToken cancellationToken)
    {
        var reader = new QueryReader(Request.Query);
        return Download(await mediator.Send(new GetSalaryDeclarationXmlQuery(reader.ReadInt("year"), reader.ReadText("version")), cancellationToken).ConfigureAwait(false));
    }

    /// <summary>Builds the data of the monthly social security declaration (year and month are required).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("uniemens", Name = "payroll.exports.uniemens")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<PayrollFilingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UniEmens(CancellationToken cancellationToken)
    {
        var reader = new QueryReader(Request.Query);
        return await LoadedAsync(await mediator.Send(new GetUniEmensQuery(reader.ReadInt("year"), reader.ReadInt("month")), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Downloads the withholding tax statement of a canton as a CSV file (year, period_type, period and canton are required).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The CSV file.</returns>
    [HttpGet("withholding-statement", Name = "payroll.exports.withholding-statement")]
    [ModuleAccess(Module)]
    [Produces("text/csv")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> WithholdingStatement(CancellationToken cancellationToken)
    {
        var reader = new QueryReader(Request.Query);
        var query = new ExportWithholdingStatementQuery(reader.ReadInt("year"), reader.ReadText("period_type"), reader.ReadInt("period"), reader.ReadText("canton"));
        return Download(await mediator.Send(query, cancellationToken).ConfigureAwait(false));
    }

    private FileContentResult Download(PayrollDownloadFile file) => File(file.Content.ToArray(), file.ContentType, file.FileName);
}
