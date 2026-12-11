// <copyright file="InventoryOutboundController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Inventory;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Inventory.Outbound;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The stock held for the sales orders of the active tenant (Laravel "OutboundController" and "SalesOrderAutoReservationController",
/// module "inventory").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/inventory")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InventoryOutboundController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = InventoryLabelsController.Module;

    /// <summary>
    /// Lists the reservation runs of the sales orders, latest first, with the grid protocol. "warehouse_id" and "status" ("pending",
    /// "reserved", "partial" or "failed") keep the runs of a warehouse or in a status.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of runs, or the bare values of a values request.</returns>
    [HttpGet("sales-order-auto-reservations", Name = "inventory.sales-order-auto-reservations.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SalesOrderAutoReservationDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AutoReservations(CancellationToken cancellationToken)
    {
        var (warehouse, warehouseRequested) = InventoryQuery.Uuid(Request.Query, "warehouse_id");
        var query = new ListSalesOrderAutoReservationsQuery(GridRequestReader.Read(Request.Query), warehouse, warehouseRequested, InventoryQuery.Text(Request.Query, "status"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("inventory.sales_order_reservations.listed", "Sales order reservations retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Reserves the stock of the lines of a sales order in a warehouse ("warehouse_id", required; "expires_at", a future moment): each
    /// line whose product is a stock item takes what the warehouse has available, up to the quantity of the line, and the run reports how
    /// many lines were covered and how much fell short. Running it again reserves only what is still missing. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The sales order.</param>
    /// <param name="body">The warehouse and the expiry.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The run.</returns>
    [HttpPost("sales-orders/{id:guid}/reserve", Name = "inventory.sales-orders.reserve")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SalesOrderAutoReservationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reserve(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ReserveSalesOrderCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(ReservationPayload.ReserveOrder(body, reader, id), validator, cancellationToken).ConfigureAwait(false);
        var run = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.sales_orders.reserved", "Sales order stock reserved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(run, message));
    }

    /// <summary>
    /// Releases every reservation a sales order holds and clears the reserved quantity of its lines. Send an "Idempotency-Key" header to
    /// make retries safe.
    /// </summary>
    /// <param name="id">The sales order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of reservations released.</returns>
    [HttpPost("sales-orders/{id:guid}/release-reservations", Name = "inventory.sales-orders.release-reservations")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ReleasedReservationsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ReleaseReservations(Guid id, CancellationToken cancellationToken)
    {
        var released = await mediator.Send(new ReleaseSalesOrderReservationsCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.sales_orders.released", "Sales order reservations released successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(released, message));
    }
}
