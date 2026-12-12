// <copyright file="InventorySerialsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Inventory;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Inventory.Repairs;
using FatturaFacile.Application.Inventory.Serials;
using FatturaFacile.Application.Inventory.Traceability;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The serial numbers of the active tenant (Laravel "StockSerialController", module "inventory"): one record per serial-numbered unit with its
/// position, status, compliance restriction, customer and warranty.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/inventory/serials")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InventorySerialsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = InventoryLabelsController.Module;

    /// <summary>
    /// Lists the serial numbers, newest first, with the grid protocol. "stock_item_id", "lot_id", "status", "compliance_status",
    /// "warehouse_id" and "customer_id" keep the serial numbers of an item, lot, status, warehouse or customer, "warranty_active" those
    /// whose warranty covers today (or not), and "search" looks in the serial number, the SKU and the item name.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of serial numbers, or the bare values of a values request.</returns>
    [HttpGet("", Name = "inventory.serials.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<StockSerialDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var (item, itemRequested) = InventoryQuery.Uuid(Request.Query, "stock_item_id");
        var (lot, lotRequested) = InventoryQuery.Uuid(Request.Query, "lot_id");
        var (warehouse, warehouseRequested) = InventoryQuery.Uuid(Request.Query, "warehouse_id");
        var (customer, customerRequested) = InventoryQuery.Uuid(Request.Query, "customer_id");
        var query = new ListStockSerialsQuery(
            GridRequestReader.Read(Request.Query),
            item,
            itemRequested,
            lot,
            lotRequested,
            InventoryQuery.Text(Request.Query, "status"),
            InventoryQuery.Text(Request.Query, "compliance_status"),
            warehouse,
            warehouseRequested,
            customer,
            customerRequested,
            InventoryQuery.Boolean(Request.Query, "warranty_active"),
            InventoryQuery.Text(Request.Query, "search"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("inventory.serials.listed", "Serial numbers retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Records a serial number of an item (unique per item). A warranty that starts without an end ends after the warranty months (24
    /// when none are sent). "stock_lot_id" is accepted for "lot_id" and "current_location_id" for "current_warehouse_bin_id". Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The fields of the serial number.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The serial number.</returns>
    [HttpPost("", Name = "inventory.serials.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<StockSerialDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateStockSerialCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(SerialPayload.Create(body, reader), validator, cancellationToken).ConfigureAwait(false);
        var serial = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.serials.created", "Serial number created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(serial, message));
    }

    /// <summary>
    /// Looks a serial number up by its record ("id") or by its text ("serial_number"; the record wins when both are sent) and shows it
    /// with its warranty status.
    /// </summary>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The serial number.</returns>
    [HttpGet("warranty-lookup", Name = "inventory.serials.warranty-lookup")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<StockSerialDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> WarrantyLookup([FromServices] IValidator<LookupStockSerialQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = await reader.EnsureTypesAsync(SerialPayload.Lookup(InventoryQuery.AsObject(Request.Query), reader), validator, cancellationToken).ConfigureAwait(false);
        var serial = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.serials.retrieved", "Serial number retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(serial, message));
    }

    /// <summary>
    /// Gets a serial number with the names of its item, lot, warehouse, bin and customer and its warranty status.
    /// </summary>
    /// <param name="id">The serial number record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The serial number.</returns>
    [HttpGet("{id:guid}", Name = "inventory.serials.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<StockSerialDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var serial = await mediator.Send(new GetStockSerialQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.serials.retrieved", "Serial number retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(serial, message));
    }

    /// <summary>
    /// Changes a serial number; a field that is not sent stays as it is and a field sent as null is cleared. Send an "Idempotency-Key"
    /// header to make retries safe.
    /// </summary>
    /// <param name="id">The serial number record.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The changed serial number.</returns>
    [HttpPatch("{id:guid}", Name = "inventory.serials.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<StockSerialDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateStockSerialCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(SerialPayload.Update(body, reader, id), validator, cancellationToken).ConfigureAwait(false);
        var serial = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.serials.updated", "Serial number updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(serial, message));
    }

    /// <summary>
    /// Overrides or extends the warranty of a serial number: "warranty_months" (1 to 240), "warranty_start_date",
    /// "warranty_end_date", "warranty_terms" and "notes"; a field that is not sent stays as it is, and a warranty that starts without an
    /// end ends after the warranty months (24 when none are known). Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The serial number record.</param>
    /// <param name="body">The warranty fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The changed serial number.</returns>
    [HttpPatch("{id:guid}/warranty", Name = "inventory.serials.warranty.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<StockSerialDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateWarranty(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateSerialWarrantyCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(SerialPayload.Warranty(body, reader, id), validator, cancellationToken).ConfigureAwait(false);
        var serial = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.serials.warranty_updated", "Serial number warranty updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(serial, message));
    }

    /// <summary>
    /// Records the sale and the warranty of a serial number: the customer ("contact_id"), the purchase (date, value and currency) and the
    /// warranty dates and terms. The period is the seller's: nothing is assumed. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The serial number record.</param>
    /// <param name="body">The sale and warranty.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The warranty of the serial number.</returns>
    [HttpPut("{id:guid}/warranty", Name = "inventory.serials.warranty")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SerialWarrantyDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RecordWarranty(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RecordSerialWarrantyCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(SerialPayload.RecordWarranty(body, reader, id), validator, cancellationToken).ConfigureAwait(false);
        var warranty = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.serials.warranty_recorded", "Serial number warranty recorded successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(warranty, message));
    }

    /// <summary>
    /// The one-click precautionary block of a serial number (by default "blocked") with a required reason. Needs the
    /// "inventory.serials.block" permission. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The serial number record.</param>
    /// <param name="body">The reason and the optional status.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The restricted serial number.</returns>
    [HttpPost("{id:guid}/block", Name = "inventory.serials.block")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<StockSerialDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Block(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<BlockStockSerialCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(SerialPayload.Block(body ?? default, reader, id), validator, cancellationToken).ConfigureAwait(false);
        var serial = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.serials.blocked", "Serial number blocked successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(serial, message));
    }

    /// <summary>
    /// Puts a serial number in quarantine (by default "quarantine"; the reason is optional). Needs the "inventory.serials.block"
    /// permission. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The serial number record.</param>
    /// <param name="body">The optional reason and status.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The restricted serial number.</returns>
    [HttpPost("{id:guid}/quarantine", Name = "inventory.serials.quarantine")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<StockSerialDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Quarantine(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<QuarantineStockSerialCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(SerialPayload.Quarantine(body ?? default, reader, id), validator, cancellationToken).ConfigureAwait(false);
        var serial = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.serials.quarantined", "Serial number quarantined successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(serial, message));
    }

    /// <summary>
    /// Releases a serial number from quarantine or block; the optional reason is written in its notes. Needs the
    /// "inventory.serials.block" permission. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The serial number record.</param>
    /// <param name="body">The optional reason.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The released serial number.</returns>
    [HttpPost("{id:guid}/release", Name = "inventory.serials.release")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<StockSerialDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Release(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<ReleaseStockSerialCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(SerialPayload.Release(body ?? default, reader, id), validator, cancellationToken).ConfigureAwait(false);
        var serial = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.serials.released", "Serial number released successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(serial, message));
    }

    /// <summary>
    /// Reads the genealogy graph of a serial number: its lot, the delivery note it shipped on, the invoice that billed it and the
    /// customer. "direction" is "backward", "forward" or "both" (the default).
    /// </summary>
    /// <param name="id">The serial number.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The nodes, edges and summary of the graph.</returns>
    [HttpGet("{id:guid}/graph", Name = "inventory.serials.graph")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<LotGraphDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Graph(Guid id, CancellationToken cancellationToken)
    {
        var graph = await mediator.Send(new GetSerialGraphQuery(id, InventoryQuery.Text(Request.Query, "direction")), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.serials.graph_retrieved", "Serial number genealogy graph retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(graph, message));
    }

    /// <summary>
    /// Reads the recall dossier of a serial number: where it went and the recall report of its lot. Needs the "inventory.lots.recall"
    /// permission.
    /// </summary>
    /// <param name="id">The serial number.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The recall dossier.</returns>
    [HttpGet("{id:guid}/recall", Name = "inventory.serials.recall-report")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<SerialRecallReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Recall(Guid id, CancellationToken cancellationToken)
    {
        var report = await mediator.Send(new GetSerialRecallReportQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.serials.recall_report", "Serial number recall dossier retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(report, message));
    }
}
