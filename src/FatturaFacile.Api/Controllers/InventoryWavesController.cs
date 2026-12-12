// <copyright file="InventoryWavesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Inventory;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Inventory.Waves;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Picking waves of the inventory (Laravel "OutboundController" wave routes, module "inventory"): several sales orders released
/// together, one pick list per order, staged in the same bin.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/inventory/waves")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InventoryWavesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = InventoryLabelsController.Module;

    /// <summary>Lists the waves, newest first.</summary>
    /// <param name="warehouseId">The warehouse to keep.</param>
    /// <param name="status">The status to keep.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of waves, or the distinct values of a column.</returns>
    [HttpGet("", Name = "inventory.waves.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PickWaveDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index([FromQuery(Name = "warehouse_id")] string? warehouseId, [FromQuery(Name = "status")] string? status, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListPickWavesQuery(GridRequestReader.Read(Request.Query), warehouseId, status), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("inventory.waves.listed", "Picking waves retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Releases a wave: one pick list per sales order, staged in the given bin.</summary>
    /// <param name="body">The wave.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The wave with its pick lists.</returns>
    [HttpPost("", Name = "inventory.waves.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PickWaveDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<ReleasePickWaveCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WavePayloads.ReleaseAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var wave = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.waves.released", "Picking wave released successfully", cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("inventory.waves.show", new { id = wave.Id, version = "1" }, ApiResponse.Created(wave, message));
    }

    /// <summary>Gets a wave with its pick lists and their lines.</summary>
    /// <param name="id">The wave.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The picking wave.</returns>
    [HttpGet("{id:guid}", Name = "inventory.waves.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<PickWaveDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var wave = await mediator.Send(new GetPickWaveQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.waves.retrieved", "Picking wave retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(wave, message));
    }

    /// <summary>Cancels a released wave and the pick lists of it that are not done.</summary>
    /// <param name="id">The wave.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The picking wave.</returns>
    [HttpPost("{id:guid}/cancel", Name = "inventory.waves.cancel")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PickWaveDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
    {
        var wave = await mediator.Send(new CancelPickWaveCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.waves.cancelled", "Picking wave cancelled successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(wave, message));
    }
}
