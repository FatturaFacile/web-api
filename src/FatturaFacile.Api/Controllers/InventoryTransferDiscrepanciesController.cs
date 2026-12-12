// <copyright file="InventoryTransferDiscrepanciesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Inventory;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Inventory.Transfers;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The shortages and damages of the transfer orders and their sign-off by a manager (Laravel "StockTransferController::discrepancies",
/// "resolveDiscrepancy" and "resolveTransferDiscrepancy", module "inventory").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/inventory")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InventoryTransferDiscrepanciesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = InventoryLabelsController.Module;

    /// <summary>
    /// Lists the discrepancies of the transfer orders, the latest first, with the grid protocol. "status" keeps the ones in a status.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of discrepancies, or the bare values of a values request.</returns>
    [HttpGet("transfer-discrepancies", Name = "inventory.transfer-discrepancies.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<TransferDiscrepancyDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = new ListTransferDiscrepanciesQuery(GridRequestReader.Read(Request.Query), InventoryQuery.Text(Request.Query, "status"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("inventory.transfer_discrepancies.listed", "Transfer discrepancies retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Resolves a discrepancy by its id: "resolution" is "approved_write_off", "carrier_claim" or "returned_to_origin". The stock that is
    /// still on the transit bin is written off, claimed or sent back, and the order is closed with the last discrepancy. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The discrepancy.</param>
    /// <param name="body">The resolution.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resolved discrepancy.</returns>
    [HttpPost("transfer-discrepancies/{id:guid}/resolve", Name = "inventory.transfer-discrepancies.resolve")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TransferDiscrepancyDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Resolve(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<ResolveTransferDiscrepancyCommand> validator, CancellationToken cancellationToken) =>
        ResolveAsync(id, orderId: null, body, validator, cancellationToken);

    /// <summary>
    /// Resolves a discrepancy of a transfer order; the discrepancy must belong to the order. Send an "Idempotency-Key" header to make
    /// retries safe.
    /// </summary>
    /// <param name="id">The transfer order.</param>
    /// <param name="discrepancyId">The discrepancy.</param>
    /// <param name="body">The resolution.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resolved discrepancy.</returns>
    [HttpPost("transfer-orders/{id:guid}/discrepancies/{discrepancyId:guid}/resolve", Name = "inventory.transfer-orders.discrepancies.resolve")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TransferDiscrepancyDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> ResolveOfOrder(Guid id, Guid discrepancyId, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<ResolveTransferDiscrepancyCommand> validator, CancellationToken cancellationToken) =>
        ResolveAsync(discrepancyId, id, body, validator, cancellationToken);

    private async Task<IActionResult> ResolveAsync(Guid discrepancyId, Guid? orderId, JsonElement? body, IValidator<ResolveTransferDiscrepancyCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(TransferDiscrepancyPayload.Resolve(body, reader, discrepancyId, orderId), validator, cancellationToken).ConfigureAwait(false);
        var discrepancy = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.transfer_discrepancies.resolved", "Discrepancy resolved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(discrepancy, message));
    }
}
