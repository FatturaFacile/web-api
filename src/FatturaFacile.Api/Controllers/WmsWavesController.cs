// <copyright file="WmsWavesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Wms;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Wms.Waves;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The WMS waves of the company, module "wms" (Laravel "WaveController" and "WaveActionController"): list and show, plan a wave from a wave
/// rule, release, complete and cancel it. The waves of sales orders live in the inventory module ("/api/v1/inventory/waves").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/wms/waves")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class WmsWavesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the waves, newest first.</summary>
    /// <param name="filters">The filters: warehouse and status.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of waves, or the distinct values of a column.</returns>
    [HttpGet("", Name = "wms.waves.index")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<WaveDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Index([FromQuery] WaveFilterQuery filters, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filters);
        return ListAsync(filters, cancellationToken);
    }

    /// <summary>Shows a wave.</summary>
    /// <param name="id">The wave.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The wave with its warehouse.</returns>
    [HttpGet("{id:guid}", Name = "wms.waves.show")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<WaveDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var wave = await mediator.Send(new GetWaveQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.wave_retrieved", "Wave retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(wave, message));
    }

    /// <summary>
    /// Plans a wave from an active wave rule: the open, unassigned pick tasks of the rule's warehouse that the rule selects join the new wave.
    /// Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The wave rule.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the planned wave.</returns>
    [HttpPost("plan", Name = "wms.waves.plan")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WaveDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Plan([FromBody] JsonElement body, [FromServices] IValidator<PlanWaveCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsPayload.PlanWaveAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var wave = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.wave_planned", "Wave planned successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(wave, message));
    }

    /// <summary>Releases a planned wave to the floor. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The wave.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The wave as it is now.</returns>
    [HttpPost("{id:guid}/release", Name = "wms.waves.release")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WaveDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Release(Guid id, CancellationToken cancellationToken) =>
        ActAsync(id, WaveAction.Release, "wms.messages.wave_released", "Wave released", cancellationToken);

    /// <summary>Completes a released wave once every task is closed. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The wave.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The wave as it is now.</returns>
    [HttpPost("{id:guid}/complete", Name = "wms.waves.complete")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WaveDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Complete(Guid id, CancellationToken cancellationToken) =>
        ActAsync(id, WaveAction.Complete, "wms.messages.wave_completed", "Wave completed", cancellationToken);

    /// <summary>
    /// Cancels a planned or released wave before any work started and frees its tasks. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The wave.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The wave as it is now.</returns>
    [HttpPost("{id:guid}/cancel", Name = "wms.waves.cancel")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WaveDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken) =>
        ActAsync(id, WaveAction.Cancel, "wms.messages.wave_cancelled", "Wave cancelled", cancellationToken);

    private async Task<IActionResult> ListAsync(WaveFilterQuery filters, CancellationToken cancellationToken)
    {
        var query = new ListWavesQuery(GridRequestReader.Read(Request.Query), filters.WarehouseId, filters.Status);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("wms.messages.waves_retrieved", "Waves", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    private async Task<IActionResult> ActAsync(Guid id, WaveAction action, string key, string fallback, CancellationToken cancellationToken)
    {
        var wave = await mediator.Send(new ActOnWaveCommand(id, action), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(wave, message));
    }
}
