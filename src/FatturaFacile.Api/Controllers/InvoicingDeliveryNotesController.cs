// <copyright file="InvoicingDeliveryNotesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.CustomFields;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Invoicing;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sales.DeliveryNotes;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Delivery notes (DDT) of the invoicing module (Laravel "DeliveryNoteController", "api/v1/invoicing/delivery-notes"): the
/// list and show routes reuse the handlers of "sales/delivery-notes"; a note is created as a draft for an order, dispatched
/// when the goods leave and confirmed when the customer receives them. The logistics permissions of the Laravel routes
/// ("delivery_notes.view", "create" and "issue") are not ported: the invoicing module access decides, and the stock effects
/// of the dispatch (stock movement, reservation release, lot and serial traceability, credit block) are deferred until
/// warehouses are migrated.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/invoicing/delivery-notes")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InvoicingDeliveryNotesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the delivery notes (grid protocol, "per_page" up to 200), newest document date first.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("", Name = "invoicing.delivery-notes.index")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DeliveryNoteDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListDeliveryNotesQuery(GridRequestReader.Read(Request.Query), CustomFields: CustomFieldQueryReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("sales.messages.delivery_notes_list", "Delivery notes retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Creates a draft delivery note for an order: the lines to ship, each within its open quantity, and the transport data.
    /// Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The order, the lines and the transport data.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The draft delivery note.</returns>
    [HttpPost("", Name = "invoicing.delivery-notes.store")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DeliveryNoteDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateDraftDeliveryNoteCommand> validator, CancellationToken cancellationToken)
    {
        var payload = DraftDeliveryNotePayload.Parse(body);
        var note = await mediator.Send(await payload.EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("invoicing.messages.delivery_note_created", "Delivery note created", cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("invoicing.delivery-notes.show", new { id = note.Id, version = "1" }, ApiResponse.Success(note, message));
    }

    /// <summary>
    /// Gets a delivery note with its lines; a note that does not show prices leaves the unit price and the tax rate of its
    /// lines out.
    /// </summary>
    /// <param name="id">The delivery note identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The delivery note.</returns>
    [HttpGet("{id:guid}", Name = "invoicing.delivery-notes.show")]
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
    /// Dispatches a draft delivery note, because the goods leave: the note is issued and its shipping status becomes
    /// dispatched. A note leaves once (422 on "status").
    /// </summary>
    /// <param name="id">The delivery note identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dispatched delivery note.</returns>
    [HttpPost("{id:guid}/dispatch", Name = "invoicing.delivery-notes.dispatch")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DeliveryNoteDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Dispatch(Guid id, CancellationToken cancellationToken)
    {
        var note = await mediator.Send(new DispatchDeliveryNoteCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("invoicing.messages.delivery_note_dispatched", "Delivery note dispatched", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(note, message));
    }

    /// <summary>
    /// Records that the customer received the goods of a dispatched delivery note (422 on "status" for a note that did not
    /// leave); the first delivery time is kept.
    /// </summary>
    /// <param name="id">The delivery note identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The delivered delivery note.</returns>
    [HttpPost("{id:guid}/confirm", Name = "invoicing.delivery-notes.confirm")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DeliveryNoteDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Confirm(Guid id, CancellationToken cancellationToken)
    {
        var note = await mediator.Send(new ConfirmDeliveryNoteCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("invoicing.messages.delivery_note_confirmed", "Delivery confirmed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(note, message));
    }
}
