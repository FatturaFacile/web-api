// <copyright file="WmsDockDoorsController.cs" company="Fattura Facile">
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
using FatturaFacile.Application.Wms.DockDoors;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The dock doors of the warehouses, module "wms" (Laravel "DockDoorController"): list, create, show, change and delete.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/wms/dock-doors")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class WmsDockDoorsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the dock doors by code.</summary>
    /// <param name="warehouseId">The warehouse to keep.</param>
    /// <param name="direction">The direction to keep ("inbound", "outbound" or "both").</param>
    /// <param name="isActive">The state to keep.</param>
    /// <param name="search">Part of the code or the name.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of doors, or the distinct values of a column.</returns>
    [HttpGet("", Name = "wms.dock-doors.index")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DockDoorDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "warehouse_id")] string? warehouseId,
        [FromQuery(Name = "direction")] string? direction,
        [FromQuery(Name = "is_active")] string? isActive,
        [FromQuery(Name = "search")] string? search,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListDockDoorsQuery(GridRequestReader.Read(Request.Query), warehouseId, direction, isActive, search), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("wms.messages.dock_doors_retrieved", "Dock doors", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Creates a dock door of a warehouse of the company. The code is unique in the warehouse. Send an "Idempotency-Key" header to make
    /// retries safe.
    /// </summary>
    /// <param name="body">The door.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the door.</returns>
    [HttpPost("", Name = "wms.dock-doors.store")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DockDoorDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateDockDoorCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsPayload.CreateDockDoorAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var door = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.dock_door_created", "Dock door created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(door, message));
    }

    /// <summary>Shows a dock door with its warehouse.</summary>
    /// <param name="id">The door.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The door with its warehouse.</returns>
    [HttpGet("{id:guid}", Name = "wms.dock-doors.show")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<DockDoorDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var door = await mediator.Send(new GetDockDoorQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.dock_door_retrieved", "Dock door retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(door, message));
    }

    /// <summary>
    /// Changes a dock door; a field that is not sent stays as it is and the warehouse never changes. Send an "Idempotency-Key" header to
    /// make retries safe.
    /// </summary>
    /// <param name="id">The door.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The door as it is now.</returns>
    [HttpPut("{id:guid}", Name = "wms.dock-doors.update")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DockDoorDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateDockDoorCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsPayload.UpdateDockDoorAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var door = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.dock_door_updated", "Dock door updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(door, message));
    }

    /// <summary>Deletes a dock door (soft delete). Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The door.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>204 without content.</returns>
    [HttpDelete("{id:guid}", Name = "wms.dock-doors.destroy")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteDockDoorCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }
}
