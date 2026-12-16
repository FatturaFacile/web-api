// <copyright file="FxHedgingCashPoolsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.FxHedging;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.FxHedging.CashPools;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The group cash pool structures and their lifecycle, module "treasury".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/fx-hedging/cash-pools")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class FxHedgingCashPoolsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = FxHedgingController.Module;

    /// <summary>Lists the group cash pool structures by name. Query filters: status and pooling_type.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of pools, or the distinct values of a column.</returns>
    [HttpGet(Name = "fx-hedging.cash-pools.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CashPoolDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = new ListCashPoolsQuery(GridRequestReader.Read(Request.Query), FxHedgingPayload.PoolFilter(Request.Query));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("fx_hedging.messages.listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Creates a draft cash pool structure. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The pool.</returns>
    [HttpPost(Name = "fx-hedging.cash-pools.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CashPoolDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateCashPoolCommand> validator, CancellationToken cancellationToken)
    {
        var command = await FxHedgingPayload.PoolAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fx_hedging.messages.pool_saved", "The cash pool was saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Shows a cash pool with its participants.</summary>
    /// <param name="id">The pool.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The pool and its participants.</returns>
    [HttpGet("{id:guid}", Name = "fx-hedging.cash-pools.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CashPoolDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCashPoolQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fx_hedging.messages.loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Changes a cash pool that is not closed; the fields that are not sent keep their value. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The pool.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The changed pool.</returns>
    [HttpPut("{id:guid}", Name = "fx-hedging.cash-pools.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CashPoolDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateCashPoolCommand> validator, CancellationToken cancellationToken)
    {
        var command = await FxHedgingPayload.PoolChangeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fx_hedging.messages.pool_saved", "The cash pool was saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Activates a draft or suspended pool after validating every participant rate against the ESTV safe harbour; with the "block" enforcement a breach
    /// refuses the activation (the audit trail is kept). Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The pool.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The pool and the safe harbour status of its participants.</returns>
    [HttpPost("{id:guid}/activate", Name = "fx-hedging.cash-pools.activate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ActivateCashPoolResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Activate(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ActivateCashPoolCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fx_hedging.messages.pool_activated", "The cash pool was activated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Suspends a pool that is not closed. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The pool.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The suspended pool.</returns>
    [HttpPost("{id:guid}/suspend", Name = "fx-hedging.cash-pools.suspend")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CashPoolDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Suspend(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SuspendCashPoolCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fx_hedging.messages.pool_status_changed", "The status of the cash pool was changed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Closes a pool that is not closed. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The pool.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The closed pool.</returns>
    [HttpPost("{id:guid}/close", Name = "fx-hedging.cash-pools.close")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CashPoolDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Close(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CloseCashPoolCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fx_hedging.messages.pool_status_changed", "The status of the cash pool was changed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
