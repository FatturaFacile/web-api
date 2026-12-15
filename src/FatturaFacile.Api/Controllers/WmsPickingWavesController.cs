// <copyright file="WmsPickingWavesController.cs" company="Fattura Facile">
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
using FatturaFacile.Application.Wms.PickingWaveRules;
using FatturaFacile.Application.Wms.PickingWaves;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Picking waves: simulate, generate, list, release, assign, re-route, cancel and print.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The response messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/wms/picking/waves")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class WmsPickingWavesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists picking waves, newest first.</summary>
    /// <param name="filters">The filters.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of waves.</returns>
    [HttpGet("", Name = "wms.picking.waves.index")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PickingWaveDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Index([FromQuery] PickingWaveFilterQuery filters, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filters);
        return IndexCoreAsync(filters, cancellationToken);
    }

    /// <summary>Generates a draft wave: selects the open orders, holds their stock and builds the routed tasks.</summary>
    /// <param name="body">The filters and options.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Its current view.</returns>
    [HttpPost("", Name = "wms.picking.waves.store")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PickingWaveDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreatePickingWaveCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsPickingWavePayload.CreateAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var wave = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.picking_wave_created", "Picking wave generated successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(wave, message));
    }

    /// <summary>Simulates a wave without holding stock.</summary>
    /// <param name="body">The filters.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The preview.</returns>
    [HttpPost("preview", Name = "wms.picking.waves.preview")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<PickingWavePreviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Preview(
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<PreviewPickingWaveDraftQuery> validator,
        CancellationToken cancellationToken)
    {
        var query = await WmsPickingWavePayload.PreviewAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var preview = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.picking_wave_preview_retrieved", "Wave preview retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(preview, message));
    }

    /// <summary>Reads a wave with its orders, routed tasks and bin positions.</summary>
    /// <param name="id">The wave.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Its current view.</returns>
    [HttpGet("{id:guid}", Name = "wms.picking.waves.show")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<PickingWaveDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> Show(Guid id, CancellationToken cancellationToken) =>
        RespondAsync(new GetPickingWaveQuery(id), "picking_wave_retrieved", "Picking wave retrieved", cancellationToken);

    /// <summary>Changes the notes, planned start or operator of a wave.</summary>
    /// <param name="id">The wave.</param>
    /// <param name="body">The changes.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Its current view.</returns>
    [HttpPut("{id:guid}", Name = "wms.picking.waves.update")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PickingWaveDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdatePickingWaveCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsPickingWavePayload.UpdateAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        return await RespondAsync(command, "picking_wave_updated", "Picking wave updated successfully", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Deletes a draft or cancelled wave and gives its stock holds back.</summary>
    /// <param name="id">The wave.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("{id:guid}", Name = "wms.picking.waves.destroy")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeletePickingWaveCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Releases a draft wave to the floor.</summary>
    /// <param name="id">The wave.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Its current view.</returns>
    [HttpPost("{id:guid}/release", Name = "wms.picking.waves.release")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PickingWaveDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Release(Guid id, CancellationToken cancellationToken) =>
        RespondAsync(new ActOnPickingWaveCommand(id, PickingWaveAction.Release), "picking_wave_released", "Picking wave released", cancellationToken);

    /// <summary>Assigns the operator and/or the cart.</summary>
    /// <param name="id">The wave.</param>
    /// <param name="body">The assignment.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Its current view.</returns>
    [HttpPost("{id:guid}/assign", Name = "wms.picking.waves.assign")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PickingWaveDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Assign(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<AssignPickingWaveCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsPickingWavePayload.AssignAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        return await RespondAsync(command, "picking_wave_assigned", "Picking wave assigned", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Routes the stops again while nothing was picked.</summary>
    /// <param name="id">The wave.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Its current view.</returns>
    [HttpPost("{id:guid}/recalculate-route", Name = "wms.picking.waves.recalculate-route")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PickingWaveDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> RecalculateRoute(Guid id, CancellationToken cancellationToken) =>
        RespondAsync(new ActOnPickingWaveCommand(id, PickingWaveAction.RecalculateRoute), "picking_wave_route_recalculated", "Route recalculated", cancellationToken);

    /// <summary>Cancels a wave nothing was picked in.</summary>
    /// <param name="id">The wave.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Its current view.</returns>
    [HttpPost("{id:guid}/cancel", Name = "wms.picking.waves.cancel")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PickingWaveDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken) =>
        RespondAsync(new ActOnPickingWaveCommand(id, PickingWaveAction.Cancel), "picking_wave_cancelled", "Picking wave cancelled", cancellationToken);

    /// <summary>Reads the serpentine pick list: data, HTML or PDF.</summary>
    /// <param name="id">The wave.</param>
    /// <param name="format">"json" (default), "html" or "pdf".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The pick list.</returns>
    [HttpGet("{id:guid}/pick-list", Name = "wms.picking.waves.pick-list")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<PickingWaveDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> PickList(Guid id, [FromQuery] string? format, CancellationToken cancellationToken)
    {
        var document = await mediator.Send(new GetPickListQuery(id, format?.ToLowerInvariant()), cancellationToken).ConfigureAwait(false);
        if (document.Wave is { } wave)
        {
            return Ok(ApiResponse.Success(wave));
        }

        if (document.Html is { } html)
        {
            return Content(html, "text/html; charset=utf-8");
        }

        Response.Headers.ContentDisposition = $"inline; filename=\"{document.FileName}\"";
        return File(document.Pdf.ToArray(), "application/pdf");
    }

    private async Task<IActionResult> IndexCoreAsync(PickingWaveFilterQuery filters, CancellationToken cancellationToken)
    {
        var query = new ListPickingWavesQuery(GridRequestReader.Read(Request.Query))
        {
            WarehouseId = filters.WarehouseId,
            WaveStatus = filters.WaveStatus,
            Strategy = filters.Strategy,
            AssignedUserId = filters.AssignedUserId,
            Search = filters.Search,
        };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("wms.messages.picking_waves_retrieved", "Picking waves", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    private async Task<IActionResult> RespondAsync(IRequest<PickingWaveDto> request, string key, string fallback, CancellationToken cancellationToken)
    {
        var wave = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages." + key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(wave, message));
    }
}
