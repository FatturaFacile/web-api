// <copyright file="InvoicesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.CustomFields;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Sales;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Sales invoices of the active tenant (Laravel "InvoiceController", "InvoicePaymentController", module "invoicing"):
/// list, creation (which issues the document, a proforma excepted), show, update of the notes, print language and due date,
/// deletion of a document that was not issued, conversion of a proforma and the payments of an invoice. The electronic
/// invoice, the Swiss QR-bill, the cross-border checks and the reminders have their own controllers.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/sales/invoices")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InvoicesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the invoices ("payment_status", "jurisdiction" and "search" filters, grid protocol, "per_page" up to 200),
    /// newest document date first.
    /// </summary>
    /// <param name="paymentStatus">The exact payment status filter.</param>
    /// <param name="jurisdiction">The jurisdiction filter, "IT" or "CH" in any case.</param>
    /// <param name="search">The text searched in the invoice number and in the name of the customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [RoleRule("invoicing.invoices.view")]
    [HttpGet("", Name = "sales.invoices.index")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<InvoiceDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "payment_status")] string? paymentStatus,
        [FromQuery] string? jurisdiction,
        [FromQuery] string? search,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListInvoicesQuery(GridRequestReader.Read(Request.Query), paymentStatus, jurisdiction, search, CustomFieldQueryReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("sales.messages.invoices_list", "Invoices retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Creates and issues a sales document with its lines. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The invoice fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created invoice.</returns>
    [RoleRule("invoicing.invoices.create")]
    [HttpPost("", Name = "sales.invoices.store")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InvoiceDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateInvoiceCommand> validator, CancellationToken cancellationToken)
    {
        var command = await InvoicePayload.Parse(body).EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false);
        var invoice = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.invoice_created", "Invoice created successfully", cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("sales.invoices.show", new { id = invoice.Id, version = "1" }, ApiResponse.Success(invoice, message));
    }

    /// <summary>
    /// Gets an invoice with its customer summary and its lines.
    /// </summary>
    /// <param name="id">The invoice identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The invoice.</returns>
    [RoleRule("invoicing.invoices.view")]
    [HttpGet("{id:guid}", Name = "sales.invoices.show")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<InvoiceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var invoice = await mediator.Send(new GetInvoiceQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.invoice_retrieved", "Invoice details retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(invoice, message));
    }

    /// <summary>
    /// Updates the notes, the print language and the due date of an invoice. A paid invoice cannot be changed (403) and the
    /// due date of an issued invoice is locked (422).
    /// </summary>
    /// <param name="id">The invoice identifier.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated invoice.</returns>
    [RoleRule("invoicing.invoices.update")]
    [HttpPut("{id:guid}", Name = "sales.invoices.update")]
    [HttpPatch("{id:guid}")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InvoiceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateInvoiceCommand> validator, CancellationToken cancellationToken)
    {
        var payload = InvoiceUpdatePayload.Parse(body);
        var invoice = await mediator.Send(await payload.EnsureTypesAsync(payload.ToCommand(id), validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.invoice_updated", "Invoice updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(invoice, message));
    }

    /// <summary>
    /// Deletes an invoice that was not issued and has no payments (403 otherwise).
    /// </summary>
    /// <param name="id">The invoice identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [RoleRule("invoicing.invoices.update")]
    [HttpDelete("{id:guid}", Name = "sales.invoices.destroy")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteInvoiceCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.invoice_deleted", "Invoice deleted successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>
    /// Converts a proforma into an invoice with its own number, once.
    /// </summary>
    /// <param name="id">The proforma identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created invoice.</returns>
    [RoleRule("invoicing.invoices.create")]
    [HttpPost("{id:guid}/convert-proforma", Name = "sales.invoices.convert-proforma")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InvoiceDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ConvertProforma(Guid id, CancellationToken cancellationToken)
    {
        var invoice = await mediator.Send(new ConvertProformaCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.proforma_converted", "Proforma converted to invoice", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(invoice, message));
    }

    /// <summary>
    /// Lists the payments recorded against an invoice, oldest first.
    /// </summary>
    /// <param name="id">The invoice identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The payments.</returns>
    [RoleRule("invoicing.invoices.view")]
    [HttpGet("{id:guid}/payments", Name = "sales.invoices.payments.index")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<InvoicePaymentDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Payments(Guid id, CancellationToken cancellationToken)
    {
        var payments = await mediator.Send(new ListInvoicePaymentsQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.payments_list", "Payments retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(payments, message));
    }

    /// <summary>
    /// Records an incoming payment against an invoice; a proforma takes none and a payment cannot exceed the outstanding
    /// balance (422).
    /// </summary>
    /// <param name="id">The invoice identifier.</param>
    /// <param name="body">The payment fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The recorded payment.</returns>
    [RoleRule("invoicing.invoices.update")]
    [HttpPost("{id:guid}/payments", Name = "sales.invoices.payments.store")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InvoicePaymentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RecordPayment(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RecordInvoicePaymentCommand> validator, CancellationToken cancellationToken)
    {
        var payload = InvoicePaymentPayload.Parse(body);
        var payment = await mediator.Send(await payload.EnsureTypesAsync(payload.ToCommand(id), validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.payment_recorded", "Payment recorded successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(payment, message));
    }
}
