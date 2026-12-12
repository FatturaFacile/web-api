// <copyright file="InventoryWarehousesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Inventory;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Inventory.Bins;
using FatturaFacile.Application.Inventory.Warehouses;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The warehouses of the active tenant (Laravel "WarehouseController", "WarehouseStructureController" and "LocationTopologyController", module
/// "inventory"): the master data, the location tree and the capacity of the zones.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/inventory/warehouses")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InventoryWarehousesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = InventoryLabelsController.Module;

    /// <summary>
    /// Lists the warehouses with their zones, ordered by code, with the grid protocol. "type" keeps one warehouse type and "is_active" the
    /// active (or inactive) warehouses.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of warehouses, or the bare values of a values request.</returns>
    [HttpGet("", Name = "inventory.warehouses.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<WarehouseDetailDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = new ListInventoryWarehousesQuery(GridRequestReader.Read(Request.Query), InventoryQuery.Text(Request.Query, "type"), InventoryQuery.Boolean(Request.Query, "is_active"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("inventory.warehouses.listed", "Warehouses retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Creates a warehouse. The "code" must be unused and the "type" is one of standard, van, transit, quarantine, consignment or virtual.
    /// Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The fields of the warehouse.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The warehouse.</returns>
    [HttpPost("", Name = "inventory.warehouses.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WarehouseDetailDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateWarehouseCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(WarehousePayload.Create(body, reader), validator, cancellationToken).ConfigureAwait(false);
        var warehouse = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.warehouses.created", "Warehouse created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(warehouse, message));
    }

    /// <summary>
    /// Gets a warehouse with its zones.
    /// </summary>
    /// <param name="id">The warehouse to show.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The warehouse.</returns>
    [HttpGet("{id:guid}", Name = "inventory.warehouses.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<WarehouseDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var warehouse = await mediator.Send(new GetWarehouseQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.warehouses.retrieved", "Warehouse retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(warehouse, message));
    }

    /// <summary>
    /// Changes a warehouse (PUT or PATCH); a field that is not sent stays as it is. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The warehouse.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The changed warehouse.</returns>
    [HttpPut("{id:guid}", Name = "inventory.warehouses.update")]
    [HttpPatch("{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WarehouseDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateWarehouseCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(WarehousePayload.Update(body, reader, id), validator, cancellationToken).ConfigureAwait(false);
        var warehouse = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.warehouses.updated", "Warehouse updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(warehouse, message));
    }

    /// <summary>
    /// Deletes a warehouse. The primary warehouse and a warehouse that still holds stock are refused (422).
    /// </summary>
    /// <param name="id">The warehouse.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("{id:guid}", Name = "inventory.warehouses.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteWarehouseCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.warehouses.deleted", "Warehouse deleted successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>
    /// Gets the location hierarchy of a warehouse (zones, aisles, racks and bins) as nested nodes; the bins carry their occupancy and utilisation.
    /// </summary>
    /// <param name="id">The warehouse.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The zone nodes.</returns>
    [HttpGet("{id:guid}/tree", Name = "inventory.warehouses.tree")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<WarehouseTreeNodeDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Tree(Guid id, CancellationToken cancellationToken)
    {
        var tree = await mediator.Send(new GetWarehouseTreeQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.warehouses.tree", "Warehouse locations retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(tree, message));
    }

    /// <summary>
    /// Gets the weight, volume and bin utilisation of every zone of a warehouse.
    /// </summary>
    /// <param name="id">The warehouse.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The utilisation of each zone.</returns>
    [HttpGet("{id:guid}/capacity-summary", Name = "inventory.warehouses.capacity-summary")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ZoneCapacityDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CapacitySummary(Guid id, CancellationToken cancellationToken)
    {
        var summary = await mediator.Send(new GetWarehouseCapacitySummaryQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.warehouses.capacity_summary", "Warehouse capacity retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(summary, message));
    }

    /// <summary>
    /// Lists the zones of a warehouse, ordered by code, with the number of bins of each.
    /// </summary>
    /// <param name="id">The warehouse.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The zones.</returns>
    [HttpGet("{id:guid}/zones", Name = "inventory.warehouses.zones.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<WarehouseZoneDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Zones(Guid id, CancellationToken cancellationToken)
    {
        var zones = await mediator.Send(new ListWarehouseZonesQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.warehouses.zones_listed", "Warehouse zones retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(zones, message));
    }

    /// <summary>
    /// Lists the bins of a warehouse, ordered by code, with their location and occupancy. "zone_id" and "bin_type" narrow the list.
    /// </summary>
    /// <param name="id">The warehouse.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bins.</returns>
    [HttpGet("{id:guid}/bins", Name = "inventory.warehouses.bins.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<BinDescriptionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Bins(Guid id, CancellationToken cancellationToken)
    {
        var (zone, zoneRequested) = InventoryQuery.Uuid(Request.Query, "zone_id");
        var bins = await mediator.Send(new ListWarehouseBinsQuery(id, zone, zoneRequested, InventoryQuery.Text(Request.Query, "bin_type")), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.warehouses.bins_listed", "Warehouse bins retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(bins, message));
    }

    /// <summary>
    /// Adds a bin to a warehouse, creating its zone, aisle and rack when missing. A zone of type quarantine or transit keeps its stock out
    /// of reservations and picking. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The warehouse.</param>
    /// <param name="body">The location.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bin.</returns>
    [HttpPost("{id:guid}/locations", Name = "inventory.warehouses.locations.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WarehouseLocationDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AddLocation(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<AddWarehouseLocationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(WarehousePayload.Location(body, reader, id), validator, cancellationToken).ConfigureAwait(false);
        var location = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.warehouses.location_added", "Warehouse location added successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(location, message));
    }

    /// <summary>
    /// Generates the aisles, racks, shelves and bins of one zone in a single transaction (at most 5000 bins; refused when a barcode is
    /// taken). Only an owner or admin may. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The warehouse.</param>
    /// <param name="body">The layout.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of bins created and the first 50.</returns>
    [HttpPost("{id:guid}/locations/bulk", Name = "inventory.warehouses.locations.bulk")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BulkLocationsResultDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> BulkLocations(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<BulkGenerateWarehouseLocationsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(WarehousePayload.Bulk(body, reader, id), validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.warehouses.locations_generated", "Warehouse locations generated successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }
}
