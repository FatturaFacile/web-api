// <copyright file="FxHedgingOperationsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.FxHedging;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.FxHedging.Allocations;
using FatturaFacile.Application.FxHedging.Entries;
using FatturaFacile.Application.FxHedging.Settlement;
using FatturaFacile.Application.FxHedging.Valuations;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>The operations on an FX derivative contract: allocations, mark-to-market, settlement and the generated accounting entries, module "treasury".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/fx-hedging")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class FxHedgingOperationsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = FxHedgingController.Module;

    /// <summary>Lists the allocations of a contract to invoices and orders, the oldest first.</summary>
    /// <param name="id">The contract.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The allocations.</returns>
    [HttpGet("contracts/{id:guid}/allocations", Name = "fx-hedging.contracts.allocations")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AllocationDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Allocations(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListAllocationsQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fx_hedging.messages.listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Allocates the contract, all or part of the notional, to a customer or supplier invoice or an order. Send an "Idempotency-Key" header to make
    /// retries safe.
    /// </summary>
    /// <param name="id">The contract.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The allocation.</returns>
    [HttpPost("contracts/{id:guid}/allocations", Name = "fx-hedging.contracts.allocate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AllocationDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Allocate(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<AllocateContractCommand> validator, CancellationToken cancellationToken)
    {
        var command = await FxHedgingPayload.AllocationAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fx_hedging.messages.allocation_saved", "The allocation was saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Cancels an open allocation and frees its notional. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The allocation to cancel.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The allocation, cancelled.</returns>
    [HttpDelete("allocations/{id:guid}", Name = "fx-hedging.allocations.cancel")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AllocationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CancelAllocation(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CancelAllocationCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fx_hedging.messages.allocation_cancelled", "The allocation was cancelled.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Values the contract at a date: the effective and ineffective split and the accounting entry of the change. Send an "Idempotency-Key" header to
    /// make retries safe.
    /// </summary>
    /// <param name="id">The contract.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The contract, the valuation, the entry and the dollar-offset test.</returns>
    [HttpPost("contracts/{id:guid}/mtm", Name = "fx-hedging.contracts.mtm")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MtmResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Mtm(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<ComputeMtmCommand> validator, CancellationToken cancellationToken)
    {
        var command = await FxHedgingPayload.MtmAsync(id, BodyOrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fx_hedging.messages.mtm_computed", "The valuation was computed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the valuation history of a contract, the latest first.</summary>
    /// <param name="id">The contract.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The valuations.</returns>
    [HttpGet("contracts/{id:guid}/valuations", Name = "fx-hedging.contracts.valuations")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ValuationDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Valuations(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListValuationsQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fx_hedging.messages.listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Settles a share of the contract at the locked-in rate (an allocation, or directly at maturity) and computes the realised result. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The contract.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The contract, the allocation, the figures and the entries.</returns>
    [HttpPost("contracts/{id:guid}/settle", Name = "fx-hedging.contracts.settle")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SettlementResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Settle(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<SettleContractCommand> validator, CancellationToken cancellationToken)
    {
        var command = await FxHedgingPayload.SettlementAsync(id, BodyOrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fx_hedging.messages.settled", "The contract was settled.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the accounting entries generated for a contract (OIC 32 or FER 27).</summary>
    /// <param name="id">The contract.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entries.</returns>
    [HttpGet("contracts/{id:guid}/accounting-entries", Name = "fx-hedging.contracts.entries")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<EntryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Entries(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListEntriesQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fx_hedging.messages.listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Posts a proposed entry to the general ledger. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The contract.</param>
    /// <param name="entryId">The entry.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry, posted.</returns>
    [HttpPost("contracts/{id:guid}/accounting-entries/{entryId:guid}/post", Name = "fx-hedging.contracts.entry-post")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EntryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> PostEntry(Guid id, Guid entryId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new PostEntryCommand(id, entryId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fx_hedging.messages.entry_posted", "The entry was posted to the ledger.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private static JsonElement BodyOrEmpty(JsonElement? body) =>
        body is { ValueKind: JsonValueKind.Object } given ? given : JsonElement.Parse("{}");
}
