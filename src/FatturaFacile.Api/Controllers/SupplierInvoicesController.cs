// <copyright file="SupplierInvoicesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Purchases;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Purchases.SupplierInvoices;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Documents received from the suppliers (Laravel "PurchasesController" and "PassiveInvoiceController", module
/// "procurement"): the list and the detail, the cost account of the lines, the competence period of a line and the payment
/// of the document. The ledger postings the Laravel actions make are not ported.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/purchases/supplier-invoices")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SupplierInvoicesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the received documents ("supplier_id", "document_type" and "payment_status" filters, grid protocol, "per_page" up
    /// to 200), newest document date first.
    /// </summary>
    /// <param name="supplierId">The exact supplier filter.</param>
    /// <param name="documentType">The exact document type filter (for example "TD01" or "TD04").</param>
    /// <param name="paymentStatus">The exact payment status filter ("unpaid", "partially_paid" or "paid").</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("", Name = "purchases.supplier-invoices.index")]
    [ModuleAccess(PurchaseOrdersController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PassiveInvoiceDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index([FromQuery(Name = "supplier_id")] Guid? supplierId, [FromQuery(Name = "document_type")] string? documentType, [FromQuery(Name = "payment_status")] string? paymentStatus, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListSupplierInvoicesQuery(GridRequestReader.Read(Request.Query), supplierId, documentType, paymentStatus), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("purchases.messages.supplier_invoices", "Supplier invoices retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Gets a received document with its supplier name.
    /// </summary>
    /// <param name="id">The document identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The document.</returns>
    [HttpGet("{id:guid}", Name = "purchases.supplier-invoices.show")]
    [ModuleAccess(PurchaseOrdersController.Module)]
    [ProducesResponseType<ApiResponse<PassiveInvoiceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var invoice = await mediator.Send(new GetSupplierInvoiceQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("purchases.messages.supplier_invoice", "Supplier invoice retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(invoice, message));
    }

    /// <summary>
    /// Overrides the cost account of a received document (or of the lines in "line_ids").
    /// </summary>
    /// <param name="id">The document identifier.</param>
    /// <param name="body">The cost account and the optional lines.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The document.</returns>
    [HttpPut("{id:guid}/cost-account", Name = "purchases.supplier-invoices.cost-account")]
    [ModuleAccess(PurchaseOrdersController.Module, ModuleAccessLevel.Write)]
    [ModuleAccess(SupplierCostRulesController.LedgerModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PassiveInvoiceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CostAccount(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<OverrideCostAccountCommand> validator, CancellationToken cancellationToken)
    {
        var payload = CostAccountPayload.Parse(body);
        var invoice = await mediator.Send(await payload.EnsureTypesAsync(payload.ToCommand(id), validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("purchases.messages.cost_account_updated", "Cost account updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(invoice, message));
    }

    /// <summary>
    /// Lists the lines of a received document.
    /// </summary>
    /// <param name="id">The document identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines.</returns>
    [HttpGet("{id:guid}/lines", Name = "purchases.supplier-invoices.lines")]
    [ModuleAccess(PurchaseOrdersController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PassiveInvoiceLineDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Lines(Guid id, CancellationToken cancellationToken)
    {
        var lines = await mediator.Send(new ListSupplierInvoiceLinesQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("purchases.messages.lines_list", "Supplier invoice lines retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(lines, message));
    }

    /// <summary>
    /// Sets the competence period of a line, so its cost is deferred over the period.
    /// </summary>
    /// <param name="id">The document identifier.</param>
    /// <param name="lineId">The line identifier.</param>
    /// <param name="body">The first and the last day of the period.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The line.</returns>
    [HttpPut("{id:guid}/lines/{lineId:guid}/competence", Name = "purchases.supplier-invoices.lines.competence")]
    [ModuleAccess(PurchaseOrdersController.Module, ModuleAccessLevel.Write)]
    [ModuleAccess(SupplierCostRulesController.LedgerModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PassiveInvoiceLineDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Competence(Guid id, Guid lineId, [FromBody] JsonElement body, [FromServices] IValidator<UpdateLineCompetenceCommand> validator, CancellationToken cancellationToken)
    {
        var payload = LineCompetencePayload.Parse(body);
        var line = await mediator.Send(await payload.EnsureTypesAsync(payload.ToCommand(id, lineId), validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("purchases.messages.competence_updated", "Competence period updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(line, message));
    }

    /// <summary>
    /// Marks a received document as paid in full: a payment of its open balance is recorded.
    /// </summary>
    /// <param name="id">The document identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The document.</returns>
    [HttpPost("{id:guid}/mark-paid", Name = "purchases.supplier-invoices.mark-paid")]
    [ModuleAccess(PurchaseOrdersController.Module, ModuleAccessLevel.Write)]
    [ModuleAccess(PurchaseExportController.TreasuryModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PassiveInvoiceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> MarkPaid(Guid id, CancellationToken cancellationToken)
    {
        var invoice = await mediator.Send(new MarkSupplierInvoicePaidCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("purchases.messages.marked_paid", "Supplier invoice marked as paid", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(invoice, message));
    }
}
