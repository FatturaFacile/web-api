// <copyright file="InventoryCountsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Inventory;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Inventory.Counts;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The physical count sessions of the active tenant (Laravel "InventoryCountController" and "CountWorkflowController", module
/// "inventory"): opening a count of a warehouse, zone or bins, and listing the counts.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/inventory/counts")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InventoryCountsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = InventoryLabelsController.Module;

    /// <summary>
    /// Lists the count sessions, newest first, with the grid protocol.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The sessions, without their lines.</returns>
    [HttpGet("", Name = "inventory.counts.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<InventoryCountSessionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var (warehouse, requested) = InventoryQuery.Uuid(Request.Query, "warehouse_id");
        var query = new ListInventoryCountsQuery(GridRequestReader.Read(Request.Query), warehouse, requested, InventoryQuery.Text(Request.Query, "status"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("inventory.counts.listed", "Inventory counts retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Opens a physical count of a warehouse (optionally of one zone or some bins) with one line per stock quant it covers. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The warehouse, the kind of count, the day and the optional scope.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The session with its lines.</returns>
    [HttpPost("", Name = "inventory.counts.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InventoryCountSessionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateInventoryCountCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(CountPayload.Create(body, reader), validator, cancellationToken).ConfigureAwait(false);
        var session = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.counts.created", "Inventory count created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(session, message));
    }

    /// <summary>
    /// Lists the counts being counted (at most 200, by scheduled day); with "assigned_to=me" only the ones assigned to the current
    /// user.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The sessions, without their lines.</returns>
    [HttpGet("assigned", Name = "inventory.counts.assigned")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<InventoryCountSessionDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Assigned(CancellationToken cancellationToken)
    {
        var onlyMine = string.Equals(InventoryQuery.Text(Request.Query, "assigned_to"), "me", StringComparison.Ordinal);
        var sessions = await mediator.Send(new ListAssignedInventoryCountsQuery(onlyMine), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.counts.assigned", "Assigned inventory counts retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(sessions, message));
    }
}
