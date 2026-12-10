// <copyright file="InventoryAdjustmentsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Inventory;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Inventory.Adjustments;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Inventory adjustments of the active tenant (Laravel "InventoryAdjustmentController", module "inventory"): quantity
/// corrections on bins, posted at once when small and approved by a manager when above the threshold.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/inventory/adjustments")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InventoryAdjustmentsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = InventoryLabelsController.Module;

    /// <summary>
    /// Lists the adjustments, newest first, with the grid protocol.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of adjustments, or the bare values of a values request.</returns>
    [HttpGet("", Name = "inventory.adjustments.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<InventoryAdjustmentDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var (warehouse, requested) = InventoryQuery.Uuid(Request.Query, "warehouse_id");
        var query = new ListInventoryAdjustmentsQuery(GridRequestReader.Read(Request.Query), warehouse, requested, InventoryQuery.Text(Request.Query, "status"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("inventory.adjustments.listed", "Inventory adjustments retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Creates an adjustment. Small adjustments are posted at once; larger ones wait for approval. Send an "Idempotency-Key" header
    /// to make retries safe.
    /// </summary>
    /// <param name="body">The warehouse, the reason and the lines.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The adjustment.</returns>
    [HttpPost("", Name = "inventory.adjustments.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InventoryAdjustmentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateInventoryAdjustmentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(AdjustmentPayload.Create(body, reader), validator, cancellationToken).ConfigureAwait(false);
        var adjustment = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.adjustments.created", "Inventory adjustment created successfully", cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("inventory.adjustments.show", new { id = adjustment.Id, version = "1" }, ApiResponse.Success(adjustment, message));
    }

    /// <summary>
    /// Gets an adjustment with its lines.
    /// </summary>
    /// <param name="id">The adjustment to show.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The adjustment.</returns>
    [HttpGet("{id:guid}", Name = "inventory.adjustments.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<InventoryAdjustmentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var adjustment = await mediator.Send(new GetInventoryAdjustmentQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.adjustments.retrieved", "Inventory adjustment retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(adjustment, message));
    }

    /// <summary>
    /// Approves a pending adjustment and posts it to the stock; the creator cannot approve their own adjustment. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The adjustment to approve.</param>
    /// <param name="body">The optional reason, notes and delegate.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The adjustment.</returns>
    [HttpPost("{id:guid}/approve", Name = "inventory.adjustments.approve")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InventoryAdjustmentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Approve(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<ApproveInventoryAdjustmentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(AdjustmentPayload.Approve(body ?? default, reader, id), validator, cancellationToken).ConfigureAwait(false);
        var adjustment = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.adjustments.approved", "Inventory adjustment approved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(adjustment, message));
    }

    /// <summary>
    /// Rejects a pending adjustment. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The adjustment to reject.</param>
    /// <param name="body">The optional reason, notes and delegate.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The adjustment.</returns>
    [HttpPost("{id:guid}/reject", Name = "inventory.adjustments.reject")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InventoryAdjustmentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reject(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<RejectInventoryAdjustmentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(AdjustmentPayload.Reject(body ?? default, reader, id), validator, cancellationToken).ConfigureAwait(false);
        var adjustment = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.adjustments.rejected", "Inventory adjustment rejected successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(adjustment, message));
    }
}
