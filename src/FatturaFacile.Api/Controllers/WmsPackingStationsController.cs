// <copyright file="WmsPackingStationsController.cs" company="Fattura Facile">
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
using FatturaFacile.Application.Wms.PackingStations;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The packing stations and their scales, module "wms" (Laravel "PackingStationController"): list, create, show, change, delete, read the scale and push a scale reading.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/wms/packing/stations")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class WmsPackingStationsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the packing stations by code.</summary>
    /// <param name="warehouseId">The warehouse to keep.</param>
    /// <param name="isActive">The state to keep.</param>
    /// <param name="search">Part of the code or the name.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of stations, or the distinct values of a column.</returns>
    [HttpGet("", Name = "wms.packing.stations.index")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PackingStationDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "warehouse_id")] string? warehouseId,
        [FromQuery(Name = "is_active")] string? isActive,
        [FromQuery(Name = "search")] string? search,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListPackingStationsQuery(GridRequestReader.Read(Request.Query), warehouseId, isActive, search), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("wms.messages.packing_stations_retrieved", "Packing stations", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Creates a packing station.</summary>
    /// <param name="body">The station.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The station created.</returns>
    [HttpPost("", Name = "wms.packing.stations.store")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PackingStationDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreatePackingStationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsPayload.CreatePackingStationAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var station = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.packing_station_created", "Packing station created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(station, message));
    }

    /// <summary>Reads a packing station.</summary>
    /// <param name="id">The station.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The station with its warehouse.</returns>
    [HttpGet("{id:guid}", Name = "wms.packing.stations.show")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<PackingStationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var station = await mediator.Send(new GetPackingStationQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.packing_station_retrieved", "Packing station retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(station, message));
    }

    /// <summary>Changes a packing station: only the fields that are sent change.</summary>
    /// <param name="id">The station.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The station with its warehouse.</returns>
    [HttpPut("{id:guid}", Name = "wms.packing.stations.update")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PackingStationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdatePackingStationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsPayload.UpdatePackingStationAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var station = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.packing_station_updated", "Packing station updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(station, message));
    }

    /// <summary>Removes a packing station.</summary>
    /// <param name="id">The station.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("{id:guid}", Name = "wms.packing.stations.destroy")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeletePackingStationCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Reads the scale of a station: a "network_tcp" scale is read live and its weight remembered.</summary>
    /// <param name="id">The station.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reading.</returns>
    [HttpGet("{id:guid}/scale", Name = "wms.packing.stations.scale")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<ScaleReadingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Scale(Guid id, CancellationToken cancellationToken)
    {
        var reading = await mediator.Send(new GetPackingStationScaleQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.packing_station_scale_retrieved", "Scale reading retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(reading, message));
    }

    /// <summary>Stores a weight pushed by the serial bridge of the workbench.</summary>
    /// <param name="id">The station.</param>
    /// <param name="body">The weight.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reading.</returns>
    [HttpPost("{id:guid}/scale-reading", Name = "wms.packing.stations.scale-reading")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ScaleReadingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> PushScale(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<PushScaleReadingCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsPayload.PushScaleReadingAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var reading = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.scale_reading_stored", "Scale reading stored", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(reading, message));
    }
}
