// <copyright file="ReceivablesItemsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Receivables;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sales.Receivables;
using FatturaFacile.Application.Sales.Receivables.Items;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The receivable items, their allocations and disputes (module "invoicing").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/invoicing/receivables")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ReceivablesItemsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the receivable items.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of items.</returns>
    [HttpGet("items", Name = "invoicing.receivables.items.index")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ReceivableItemDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = new ListReceivableItemsQuery(GridRequestReader.Read(Request.Query), ItemsFilterPayload.Read(Request.Query));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("receivables.messages.listed", "Receivables retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Shows one receivable item with its allocations.
    /// </summary>
    /// <param name="id">The item.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The item with its allocations.</returns>
    [HttpGet("items/{id:guid}", Name = "invoicing.receivables.items.show")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<ReceivableItemDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var item = await mediator.Send(new GetReceivableItemQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("receivables.messages.retrieved", "Receivables data retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(item, message));
    }

    /// <summary>
    /// Opens or closes the dispute of an item.
    /// </summary>
    /// <param name="id">The item.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated item.</returns>
    [HttpPost("items/{id:guid}/dispute", Name = "invoicing.receivables.items.dispute")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ReceivableItemDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Dispute(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<DisputeReceivableItemCommand> validator, CancellationToken cancellationToken)
    {
        var payload = ItemsDisputePayload.Parse(body);
        var item = await mediator.Send(await payload.EnsureTypesAsync(id, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("receivables.messages.disputed", "Dispute updated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(item, message));
    }

    /// <summary>
    /// Records allocations against receivable items in one transaction.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The allocations and the touched items.</returns>
    [HttpPost("allocations", Name = "invoicing.receivables.allocations.store")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AllocationResultDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Allocate([FromBody] JsonElement body, [FromServices] IValidator<AllocateReceivablesCommand> validator, CancellationToken cancellationToken)
    {
        var payload = ItemsAllocatePayload.Parse(body);
        var result = await mediator.Send(await payload.EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("receivables.messages.allocated", "Allocations recorded", cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("invoicing.receivables.items.index", new { version = "1" }, ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Reverses an allocation.
    /// </summary>
    /// <param name="id">The allocation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reversed allocation.</returns>
    [HttpPost("allocations/{id:guid}/reverse", Name = "invoicing.receivables.allocations.reverse")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ReceivableAllocationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reverse(Guid id, CancellationToken cancellationToken)
    {
        var allocation = await mediator.Send(new ReverseReceivableAllocationCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("receivables.messages.reversed", "Allocation reversed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(allocation, message));
    }
}
