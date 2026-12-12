// <copyright file="InventoryFefoPickingController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Inventory;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Inventory.Picking;
using FatturaFacile.Application.Inventory.ShelfLife;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The first-expired-first-out allocation and the pick confirmation with the shelf-life check (Laravel "FefoPickingController",
/// module "inventory").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/warehouse/picking")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InventoryFefoPickingController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = InventoryLabelsController.Module;

    /// <summary>
    /// Allocates the lots of a sales order, of a pick list or of a list of items first expired first out (or first in first out), after
    /// the minimum residual shelf life of the customer or channel. "mode" "simulate" (the default) only reports the plan; "execute" holds
    /// the stock and writes the pick list. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The allocation request.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plan of every item, with the warnings.</returns>
    [HttpPost("allocate-fefo", Name = "warehouse.picking.allocate-fefo")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FefoAllocationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Allocate([FromBody] JsonElement body, [FromServices] IValidator<AllocateFefoCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(FefoPayload.Allocate(body, reader), validator, cancellationToken).ConfigureAwait(false);
        var allocation = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.fefo.allocated", "Allocation planned successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(allocation, message));
    }

    /// <summary>
    /// Confirms a stop of a pick list with the quantity really picked, after the check of the minimum residual shelf life and of the FEFO
    /// sequence. A pick that breaks a rule is refused (422 for a hard block, 409 when a manager can confirm it) unless the body carries an
    /// "override" with a reason code, a justification and, when the person who picks may not authorise it, a supervisor and their
    /// password; the exception is written to the override log. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="pickList">The pick list.</param>
    /// <param name="line">The stop to confirm.</param>
    /// <param name="body">The quantity, the optional destination bin, sales channel and override.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The confirmed stop.</returns>
    [HttpPost("{pickList:guid}/lines/{line:guid}/confirm", Name = "warehouse.picking.lines.confirm")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<StockPickLineDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ConfirmLine(Guid pickList, Guid line, [FromBody] JsonElement body, [FromServices] IValidator<ConfirmPickLineCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(PickListPayload.Confirm(body, reader, pickList, line, HttpContext.Connection.RemoteIpAddress?.ToString()), validator, cancellationToken).ConfigureAwait(false);
        var confirmed = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.pick_lists.line_confirmed", "Pick line confirmed successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(confirmed, message));
    }
}
