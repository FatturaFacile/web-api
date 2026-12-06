// <copyright file="InvoicingReportsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sales.Receivables;
using FatturaFacile.Application.Sales.Receivables.Analytics;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The sales reports of the invoicing module (Laravel "SalesReportController"): the receivables aging by installment and the
/// sales register.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/invoicing/reports")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InvoicingReportsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Gets the receivables aging report: the open installments of the posted invoices by customer and bucket.
    /// </summary>
    /// <param name="asOf">The report date ("yyyy-MM-dd"); today when absent.</param>
    /// <param name="customerId">Restricts the report to a customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    [HttpGet("receivables-aging", Name = "reports.receivables-aging")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<ReceivablesAgingReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ReceivablesAging(
        [FromQuery(Name = "as_of")] string? asOf,
        [FromQuery(Name = "customer_id")] string? customerId,
        CancellationToken cancellationToken)
    {
        var report = await mediator.Send(new GetReceivablesAgingReportQuery(asOf, QueryGuids.Read(customerId)), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("receivables.messages.retrieved", "Receivables data retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(report, message));
    }

    /// <summary>
    /// Gets the sales register of a period: the posted invoices with their VAT lines and the totals by currency.
    /// </summary>
    /// <param name="from">The first day ("yyyy-MM-dd"); required.</param>
    /// <param name="to">The last day ("yyyy-MM-dd"); required, at most a year after the first.</param>
    /// <param name="documentType">Keeps only the documents of that fiscal type (for example "TD01").</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The register.</returns>
    [HttpGet("sales-register", Name = "reports.sales-register")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<SalesRegisterDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SalesRegister(
        [FromQuery] string? from,
        [FromQuery] string? to,
        [FromQuery(Name = "document_type")] string? documentType,
        CancellationToken cancellationToken)
    {
        var register = await mediator.Send(new GetSalesRegisterQuery(from, to, documentType), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("receivables.messages.retrieved", "Receivables data retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(register, message));
    }
}
