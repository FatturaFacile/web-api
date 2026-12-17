// <copyright file="ManufacturingCostingOrdersController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.ManufacturingCosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ManufacturingCosting.Orders;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Cost ledgers, cost sheets, postings and settlement of the production orders.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/manufacturing/costing/orders")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ManufacturingCostingOrdersController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "manufacturing_costing";

    /// <summary>Lists the order cost ledgers.</summary>
    /// <param name="status">The status filter.</param>
    /// <param name="search">A part of the order number.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Name = "manufacturing.costing.orders.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<OrderCostLedgerDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index([FromQuery(Name = "status")] string? status, [FromQuery(Name = "search")] string? search, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListOrderLedgersQuery(GridRequestReader.Read(Request.Query), status, search), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("manufacturingCostingApi.message.ledgers", "Order cost ledgers", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Reads the cost sheet of an order.</summary>
    /// <param name="orderId">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{orderId:guid}", Name = "manufacturing.costing.orders.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CostSheet>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid orderId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetOrderCostSheetQuery(orderId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("manufacturingCostingApi.message.cost_sheet", "Cost sheet", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the work in progress entries of an order.</summary>
    /// <param name="orderId">The order.</param>
    /// <param name="entryType">The type filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{orderId:guid}/entries", Name = "manufacturing.costing.orders.entries")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<LedgerEntryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Entries(Guid orderId, [FromQuery(Name = "entry_type")] string? entryType, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListOrderEntriesQuery(orderId, entryType), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("manufacturingCostingApi.message.entries", "Work in progress entries", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Posts labor, machine, overhead or a by-product recovery.</summary>
    /// <param name="orderId">The order.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{orderId:guid}/entries", Name = "manufacturing.costing.orders.entries.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LedgerEntryDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> PostEntry(Guid orderId, [FromBody] JsonElement body, [FromServices] IValidator<PostOrderEntryCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ManufacturingCostingPayload.EntryAsync(orderId, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("manufacturingCostingApi.message.posted", "Movement posted to WIP", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Lists the stored variances of an order.</summary>
    /// <param name="orderId">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{orderId:guid}/variances", Name = "manufacturing.costing.orders.variances")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<VarianceBreakdownDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Variances(Guid orderId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListOrderVariancesQuery(orderId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("manufacturingCostingApi.message.variances", "Variances", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Sets the valuation method and the general ledger posting.</summary>
    /// <param name="orderId">The order.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPatch("{orderId:guid}/ledger", Name = "manufacturing.costing.orders.ledger")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OrderCostLedgerDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateLedger(Guid orderId, [FromBody] JsonElement body, [FromServices] IValidator<UpdateOrderLedgerCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ManufacturingCostingPayload.LedgerAsync(orderId, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("manufacturingCostingApi.message.ledger_saved", "Ledger saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Previews the settlement of an order.</summary>
    /// <param name="orderId">The order.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{orderId:guid}/settlement/preview", Name = "manufacturing.costing.orders.preview")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SettlementPlan>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Preview(Guid orderId, [FromBody] JsonElement body, [FromServices] IValidator<PreviewSettlementQuery> validator, CancellationToken cancellationToken)
    {
        var query = await ManufacturingCostingPayload.PreviewAsync(orderId, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("manufacturingCostingApi.message.previewed", "Settlement preview calculated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Settles and closes a completed order.</summary>
    /// <param name="orderId">The order.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{orderId:guid}/settle", Name = "manufacturing.costing.orders.settle")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SettlementPlan>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Settle(Guid orderId, [FromBody] JsonElement body, [FromServices] IValidator<SettleOrderCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ManufacturingCostingPayload.SettleAsync(orderId, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("manufacturingCostingApi.message.settled", "Order costs settled and the order closed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
