// <copyright file="DeliveryNotesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.CustomFields;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sales.DeliveryNotes;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Sales delivery notes, "DDT" (Laravel "DeliveryNoteController", module "invoicing"): list, show, delete of a
/// draft and invoicing. A note is created by shipping an order (POST sales/orders/{id}/delivery-notes) or a quote
/// (POST sales/quotes/{id}/delivery-note). The granular delivery note permissions belong to a slice that is not
/// migrated yet.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/sales/delivery-notes")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class DeliveryNotesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the delivery notes (grid protocol, "per_page" up to 200), newest document date first.
    /// </summary>
    /// <param name="billable">Keeps only the notes that can still be invoiced, neither draft nor invoiced ("1", "true", "on" or "yes").</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("", Name = "sales.delivery-notes.index")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DeliveryNoteDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index([FromQuery] string? billable, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListDeliveryNotesQuery(GridRequestReader.Read(Request.Query), IsTruthy(billable), CustomFieldQueryReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("sales.messages.delivery_notes_list", "Delivery notes retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Gets a delivery note with its contact summary and its lines; a note that does not show prices leaves the unit price
    /// and the tax rate of its lines out.
    /// </summary>
    /// <param name="id">The delivery note identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The delivery note.</returns>
    [HttpGet("{id:guid}", Name = "sales.delivery-notes.show")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<DeliveryNoteDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var note = await mediator.Send(new GetDeliveryNoteQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.delivery_note_retrieved", "Delivery note retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(note, message));
    }

    /// <summary>
    /// Deletes a draft delivery note and gives its quantities back to the order lines. An issued note cannot be deleted
    /// (422): goods that come back are a sales return; an invoiced note answers 403.
    /// </summary>
    /// <param name="id">The delivery note identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("{id:guid}", Name = "sales.delivery-notes.destroy")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteDeliveryNoteCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.delivery_note_deleted", "Delivery note deleted successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>
    /// Invoices a delivery note, once: the invoice carries the lines of the note, bills the order lines by the delivered
    /// quantities and the note ends invoiced. A note that was already invoiced or has no lines is refused (422).
    /// </summary>
    /// <param name="id">The delivery note identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The issued invoice.</returns>
    [HttpPost("{id:guid}/invoice", Name = "sales.delivery-notes.invoice")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InvoiceDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CreateInvoice(Guid id, CancellationToken cancellationToken)
    {
        var invoice = await mediator.Send(new InvoiceDeliveryNoteCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.delivery_note_invoiced", "Invoice created from delivery note", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(invoice, message));
    }

    private static bool IsTruthy(string? value) =>
        value is not null && new[] { "1", "true", "on", "yes" }.Contains(value.Trim(), StringComparer.OrdinalIgnoreCase);
}
