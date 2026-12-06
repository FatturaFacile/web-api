// <copyright file="ReceivablesCustomerController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Receivables;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sales.Receivables;
using FatturaFacile.Application.Sales.Receivables.Items;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The receivables of one customer: ledger, unreconciled payments and statement (module "invoicing").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/invoicing/receivables/customers/{customerId:guid}")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ReceivablesCustomerController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// The media type of a PDF.
    /// </summary>
    public const string PdfContentType = "application/pdf";

    /// <summary>
    /// The media type of a spreadsheet.
    /// </summary>
    public const string SpreadsheetContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    /// <summary>
    /// Shows the receivables ledger of a customer.
    /// </summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ledger.</returns>
    [HttpGet("ledger", Name = "invoicing.receivables.customers.ledger")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<ReceivableLedgerDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Ledger(Guid customerId, CancellationToken cancellationToken)
    {
        var ledger = await mediator.Send(new GetReceivableLedgerQuery(customerId, ItemsFilterPayload.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(ledger, await Retrieved(cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Lists the payments of a customer that are not fully allocated.
    /// </summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The payments.</returns>
    [HttpGet("unreconciled-payments", Name = "invoicing.receivables.customers.unreconciled-payments")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<UnreconciledPaymentDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UnreconciledPayments(Guid customerId, CancellationToken cancellationToken)
    {
        var payments = await mediator.Send(new ListUnreconciledPaymentsQuery(customerId), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(payments, await Retrieved(cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Builds the statement of a customer.
    /// </summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The statement.</returns>
    [HttpGet("statement", Name = "invoicing.receivables.customers.statement")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<CustomerStatementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Statement(Guid customerId, CancellationToken cancellationToken)
    {
        var statement = await mediator.Send(new GetCustomerStatementQuery(customerId, ItemsFilterPayload.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(statement, await Retrieved(cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Downloads the statement of a customer as a PDF.
    /// </summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    [HttpGet("statement/pdf", Name = "invoicing.receivables.customers.statement.pdf")]
    [ModuleAccess(SalesOrdersController.Module)]
    [Produces(PdfContentType)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> StatementPdf(Guid customerId, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new ExportCustomerStatementQuery(customerId, ItemsFilterPayload.Read(Request.Query), Spreadsheet: false), cancellationToken).ConfigureAwait(false);
        return File(file.Content, file.ContentType, file.FileName);
    }

    /// <summary>
    /// Downloads the statement of a customer as a spreadsheet.
    /// </summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The spreadsheet.</returns>
    [HttpGet("statement/xlsx", Name = "invoicing.receivables.customers.statement.xlsx")]
    [ModuleAccess(SalesOrdersController.Module)]
    [Produces(SpreadsheetContentType)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> StatementXlsx(Guid customerId, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new ExportCustomerStatementQuery(customerId, ItemsFilterPayload.Read(Request.Query), Spreadsheet: true), cancellationToken).ConfigureAwait(false);
        return File(file.Content, file.ContentType, file.FileName);
    }

    /// <summary>
    /// Queues the delivery of the statement by mail.
    /// </summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The queued dispatch.</returns>
    [HttpPost("statement/send", Name = "invoicing.receivables.customers.statement.send")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<StatementDispatchDto>>(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SendStatement(Guid customerId, [FromBody] JsonElement body, [FromServices] IValidator<SendCustomerStatementCommand> validator, CancellationToken cancellationToken)
    {
        var payload = StatementSendPayload.Parse(body);
        var dispatch = await mediator.Send(await payload.EnsureTypesAsync(customerId, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("receivables.messages.queued", "Statement queued for delivery", cancellationToken).ConfigureAwait(false);
        return Accepted(ApiResponse.Success(dispatch, message));
    }

    private Task<string> Retrieved(CancellationToken cancellationToken) =>
        messages.TranslateAsync("receivables.messages.retrieved", "Receivables data retrieved successfully", cancellationToken);
}
