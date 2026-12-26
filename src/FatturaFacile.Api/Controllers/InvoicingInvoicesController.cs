// <copyright file="InvoicingInvoicesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.CustomFields;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Invoicing;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Sales;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Invoicing of the invoicing module that generates, approves and posts sales invoices (Laravel "InvoiceController",
/// "OrderBillingController" and the installments of "SalesReportController"): from an order or a delivery note, deferred, and the
/// lifecycle of a draft. Send an "Idempotency-Key" header to make a retry of a creating call safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/invoicing/invoices")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InvoicingInvoicesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the invoices ("payment_status", "jurisdiction" and "search" filters, grid protocol, "per_page" up to 200), newest
    /// document date first (the same list as "sales/invoices"; the "status", "contact_id" and "invoice_type" filters of
    /// Laravel are grid column filters, and the "document_kind" shortcut is not ported).
    /// </summary>
    /// <param name="paymentStatus">The exact payment status filter.</param>
    /// <param name="jurisdiction">The jurisdiction filter, "IT" or "CH" in any case.</param>
    /// <param name="search">The text searched in the invoice number and in the name of the customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("", Name = "invoicing.invoices.index")]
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
    [HttpPost("", Name = "invoicing.invoices.store")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InvoiceDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateInvoiceCommand> validator, CancellationToken cancellationToken)
    {
        var command = await InvoicePayload.Parse(body).EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false);
        var invoice = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.invoice_created", "Invoice created successfully", cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("invoicing.invoices.show", new { id = invoice.Id, version = "1" }, ApiResponse.Success(invoice, message));
    }

    /// <summary>
    /// Gets an invoice with its customer summary and its lines.
    /// </summary>
    /// <param name="id">The invoice identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The invoice.</returns>
    [HttpGet("{id:guid}", Name = "invoicing.invoices.show")]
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
    /// Invoices a sales order, in full or only for the quantities requested, with the header the caller states.
    /// </summary>
    /// <param name="orderId">The order identifier.</param>
    /// <param name="body">The optional lines and overrides.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The issued invoice.</returns>
    [HttpPost("from-order/{orderId:guid}", Name = "invoicing.invoices.from-order")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InvoiceDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> FromOrder(
        Guid orderId,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<BillSalesOrderCommand> validator,
        CancellationToken cancellationToken)
    {
        var payload = BillSalesOrderPayload.Parse(JsonBody.OrEmpty(body));
        var invoice = await mediator.Send(await payload.EnsureTypesAsync(orderId, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("invoicing.messages.invoice_from_order", "Invoice created from order", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(invoice, message));
    }

    /// <summary>
    /// Invoices a delivery note, once, with the header the caller states.
    /// </summary>
    /// <param name="deliveryNoteId">The delivery note identifier.</param>
    /// <param name="body">The optional overrides.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The issued invoice.</returns>
    [HttpPost("from-delivery/{deliveryNoteId:guid}", Name = "invoicing.invoices.from-delivery")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InvoiceDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> FromDelivery(
        Guid deliveryNoteId,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<BillDeliveryNoteCommand> validator,
        CancellationToken cancellationToken)
    {
        var payload = BillDeliveryNotePayload.Parse(JsonBody.OrEmpty(body));
        var invoice = await mediator.Send(await payload.EnsureTypesAsync(deliveryNoteId, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("invoicing.messages.invoice_from_delivery", "Invoice created from delivery note", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(invoice, message));
    }

    /// <summary>
    /// Issues one deferred invoice for several delivery notes of the same customer.
    /// </summary>
    /// <param name="body">The delivery notes and overrides.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The issued invoice.</returns>
    [HttpPost("deferred", Name = "invoicing.invoices.deferred")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InvoiceDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Deferred([FromBody] JsonElement body, [FromServices] IValidator<IssueDeferredInvoiceCommand> validator, CancellationToken cancellationToken)
    {
        var payload = IssueDeferredInvoicePayload.Parse(body);
        var invoice = await mediator.Send(await payload.EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("invoicing.messages.deferred_invoice_issued", "Deferred invoice issued", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(invoice, message));
    }

    /// <summary>
    /// Runs the deferred billing: one deferred invoice per customer for every delivery note dispatched up to a date and not billed
    /// yet. A customer that is refused is reported in "errors" and does not stop the others.
    /// </summary>
    /// <param name="body">The up-to date and optional filters.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The invoices issued and the groups refused.</returns>
    [HttpPost("deferred-run", Name = "invoicing.invoices.deferred-run")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DeferredRunResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> DeferredRun([FromBody] JsonElement body, [FromServices] IValidator<RunDeferredInvoicingCommand> validator, CancellationToken cancellationToken)
    {
        var payload = RunDeferredInvoicingPayload.Parse(body);
        var result = await mediator.Send(await payload.EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("invoicing.messages.deferred_run_completed", "Deferred invoicing completed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Approves a draft invoice (422 when it is not a draft).
    /// </summary>
    /// <param name="id">The invoice identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The approved invoice.</returns>
    [HttpPost("{id:guid}/approve", Name = "invoicing.invoices.approve")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InvoiceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Approve(Guid id, CancellationToken cancellationToken)
    {
        var invoice = await mediator.Send(new ApproveInvoiceCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("invoicing.messages.invoice_approved", "Invoice approved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(invoice, message));
    }

    /// <summary>
    /// Issues a draft or approved invoice; posting an issued invoice again returns it (422 for a proforma).
    /// </summary>
    /// <param name="id">The invoice identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The posted invoice.</returns>
    [HttpPost("{id:guid}/post", Name = "invoicing.invoices.post")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InvoiceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Post(Guid id, CancellationToken cancellationToken)
    {
        var invoice = await mediator.Send(new PostInvoiceCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("invoicing.messages.invoice_posted", "Invoice posted", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(invoice, message));
    }

    /// <summary>
    /// Gets the payment schedule of an invoice with what each installment collected.
    /// </summary>
    /// <param name="id">The invoice identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The installments.</returns>
    [HttpGet("{id:guid}/installments", Name = "invoicing.invoices.installments")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<InvoiceInstallmentsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Installments(Guid id, CancellationToken cancellationToken)
    {
        var installments = await mediator.Send(new GetInvoiceInstallmentsQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("invoicing.messages.invoice_installments", "Invoice installments retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(installments, message));
    }
}
