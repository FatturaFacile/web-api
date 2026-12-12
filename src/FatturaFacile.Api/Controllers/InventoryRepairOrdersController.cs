// <copyright file="InventoryRepairOrdersController.cs" company="Fattura Facile">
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
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The repair orders of the active tenant (Laravel "RepairOrderController", module "inventory"): a customer hands in a serial-numbered
/// item with a fault, and the repair follows it to the delivery with the spare parts taken from stock.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/inventory/repair-orders")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InventoryRepairOrdersController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = InventoryLabelsController.Module;

    /// <summary>
    /// Lists the repair orders, latest received first, with the grid protocol. "status", "contact_id" and "stock_serial_number_id" keep
    /// the repairs in a status, of a customer or of a serial number.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of repairs, or the bare values of a values request.</returns>
    [HttpGet("", Name = "inventory.repair-orders.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RepairOrderDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var (contact, contactRequested) = InventoryQuery.Uuid(Request.Query, "contact_id");
        var (serial, serialRequested) = InventoryQuery.Uuid(Request.Query, "stock_serial_number_id");
        var query = new ListRepairOrdersQuery(GridRequestReader.Read(Request.Query), InventoryQuery.Text(Request.Query, "status"), contact, contactRequested, serial, serialRequested);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("inventory.repair_orders.listed", "Repair orders retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Opens a repair of a serial number: the customer (the one of the serial number unless the body names one), the purchase value
    /// and whether the warranty covers today are copied at the intake, and the serial number goes "in_repair". Send an "Idempotency-Key"
    /// header to make retries safe.
    /// </summary>
    /// <param name="body">The serial number, the customer and the fault.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The repair.</returns>
    [HttpPost("", Name = "inventory.repair-orders.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RepairOrderDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<OpenRepairOrderCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(RepairPayload.Open(body, reader), validator, cancellationToken).ConfigureAwait(false);
        var repair = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.repair_orders.created", "Repair order opened successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(repair, message));
    }

    /// <summary>
    /// Gets a repair with its spare parts and its serial number.
    /// </summary>
    /// <param name="id">The repair order to use.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The repair.</returns>
    [HttpGet("{id:guid}", Name = "inventory.repair-orders.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<RepairOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var repair = await mediator.Send(new GetRepairOrderQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.repair_orders.retrieved", "Repair order retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(repair, message));
    }

    /// <summary>
    /// Moves a repair to another status (received, diagnosing, waiting for parts or repairing, ready, delivered; cancelled until it is
    /// ready) and records the diagnosis, the resolution and the labour amount that are sent. A delivered or cancelled repair hands the
    /// serial number back. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The repair order to use.</param>
    /// <param name="body">The new status and the notes.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The repair.</returns>
    [HttpPost("{id:guid}/status", Name = "inventory.repair-orders.status")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RepairOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Advance(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<AdvanceRepairOrderCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(RepairPayload.Advance(body, reader, id), validator, cancellationToken).ConfigureAwait(false);
        var repair = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.repair_orders.advanced", "Repair order updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(repair, message));
    }

    /// <summary>
    /// Takes a spare part out of stock for a repair that is not ready, delivered or cancelled. The cost of the line is the value of the
    /// stock movement. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The repair order to use.</param>
    /// <param name="body">The part, the quantity and the bin it comes out of.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The spare part line.</returns>
    [HttpPost("{id:guid}/parts", Name = "inventory.repair-orders.parts")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RepairOrderLineDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AddPart(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<AddRepairPartCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(RepairPayload.AddPart(body, reader, id), validator, cancellationToken).ConfigureAwait(false);
        var line = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.repair_orders.part_added", "Spare part added successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(line, message));
    }

    /// <summary>
    /// Invoices a repair outside warranty, once: a labour line and a line for each spare part, through the sales invoice flow. It answers
    /// 201 with the invoice that was created and 200 with the invoice of a repair that was invoiced already. Send an "Idempotency-Key"
    /// header to make retries safe.
    /// </summary>
    /// <param name="id">The repair order.</param>
    /// <param name="body">The VAT rate, the date and currency of the invoice and what to change on the parts.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The repair and its invoice.</returns>
    [HttpPost("{id:guid}/invoice", Name = "inventory.repair-orders.invoice")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RepairInvoiceResultDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType<ApiResponse<RepairInvoiceResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Invoice(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<InvoiceRepairOrderCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(RepairPayload.Invoice(body, reader, id), validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.repair_orders.invoiced", "Repair invoiced successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(result.Created ? StatusCodes.Status201Created : StatusCodes.Status200OK, ApiResponse.Success(result, message));
    }
}
