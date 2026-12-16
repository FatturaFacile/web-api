// <copyright file="FxHedgingCashPoolOperationsController.cs" company="Fattura Facile">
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
using FatturaFacile.Application.FxHedging.Pooling;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>The operations of a group cash pool: the tree, the scalar statement, the participants, the daily sweeps and the quarterly liquidations, module "treasury".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/fx-hedging/cash-pools/{id:guid}")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class FxHedgingCashPoolOperationsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = FxHedgingController.Module;

    /// <summary>Shows the hierarchy of a pool: the master account, the participants, the balances, the pooling mode and the safe harbour badges. Query: as_of.</summary>
    /// <param name="id">The pool.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tree.</returns>
    [HttpGet("tree", Name = "fx-hedging.cash-pools.tree")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CashPoolTreeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Tree(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(FxHedgingPayload.TreeQuery(id, Request.Query), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fx_hedging.messages.loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Shows the Hamburg scalar statement (credit and debit numbers and interest) of the intercompany current accounts. Query: from, to, participant_id.</summary>
    /// <param name="id">The pool.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>One statement per participant.</returns>
    [HttpGet("scalar-statement", Name = "fx-hedging.cash-pools.scalar-statement")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ScalarStatementDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ScalarStatement(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(FxHedgingPayload.StatementQuery(id, Request.Query), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fx_hedging.messages.loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Adds a participant to the pool. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The pool.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The participant.</returns>
    [HttpPost("participants", Name = "fx-hedging.cash-pools.participants.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ParticipantDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AddParticipant(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<AddParticipantCommand> validator, CancellationToken cancellationToken)
    {
        var command = await FxHedgingPayload.ParticipantAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fx_hedging.messages.participant_saved", "The participant was saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Changes a participant (band, intercompany account, jurisdiction, active flag); the fields that are not sent keep their value. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The pool.</param>
    /// <param name="participantId">The participant.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The changed participant.</returns>
    [HttpPut("participants/{participantId:guid}", Name = "fx-hedging.cash-pools.participants.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ParticipantDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateParticipant(Guid id, Guid participantId, [FromBody] JsonElement body, [FromServices] IValidator<UpdateParticipantCommand> validator, CancellationToken cancellationToken)
    {
        var command = await FxHedgingPayload.ParticipantChangeAsync(id, participantId, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fx_hedging.messages.participant_saved", "The participant was saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Removes a participant that has no movement or sweep; otherwise it is deactivated instead. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The pool.</param>
    /// <param name="participantId">The participant.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty response with the message.</returns>
    [HttpDelete("participants/{participantId:guid}", Name = "fx-hedging.cash-pools.participants.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RemoveParticipant(Guid id, Guid participantId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new RemoveParticipantCommand(id, participantId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fx_hedging.messages.participant_removed", "The participant was removed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>Lists the daily sweep journal of the pool, the newest day first. Query: date.</summary>
    /// <param name="id">The pool.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of sweep rows, or the distinct values of a column.</returns>
    [HttpGet("sweeps", Name = "fx-hedging.cash-pools.sweeps")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SweepDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Sweeps(Guid id, CancellationToken cancellationToken)
    {
        var query = new ListSweepsQuery(id, FxHedgingPayload.SweepDay(Request.Query), GridRequestReader.Read(Request.Query));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("fx_hedging.messages.listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Executes, or simulates, the daily sweep with the intercompany interest accrual. With the "block" enforcement a rate outside the safe harbour
    /// refuses the execution. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The pool.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The transfers, the totals and the safe harbour breaches.</returns>
    [HttpPost("sweeps", Name = "fx-hedging.cash-pools.sweep")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SweepResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Sweep(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<RunSweepCommand> validator, CancellationToken cancellationToken)
    {
        var command = await FxHedgingPayload.SweepAsync(id, BodyOrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync(
            result.Simulated ? "fx_hedging.messages.sweep_simulated" : "fx_hedging.messages.sweep_executed",
            result.Simulated ? "The sweep was simulated." : "The sweep was executed.",
            cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the posted quarterly liquidations of the pool with their notes.</summary>
    /// <param name="id">The pool.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The liquidations, the latest quarter first.</returns>
    [HttpGet("liquidations", Name = "fx-hedging.cash-pools.liquidations")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<LiquidationDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Liquidations(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListLiquidationsQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fx_hedging.messages.listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Liquidates, or simulates, the intercompany interest of a quarter: the debit and credit notes with the withholding tax and the ledger entry. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The pool.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The notes and the totals.</returns>
    [HttpPost("liquidations", Name = "fx-hedging.cash-pools.liquidate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LiquidationResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Liquidate(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<RunLiquidationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await FxHedgingPayload.LiquidationAsync(id, BodyOrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync(
            result.Simulated ? "fx_hedging.messages.liquidation_simulated" : "fx_hedging.messages.liquidation_posted",
            result.Simulated ? "The liquidation was simulated." : "The liquidation was posted.",
            cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private static JsonElement BodyOrEmpty(JsonElement? body) =>
        body is { ValueKind: JsonValueKind.Object } given ? given : JsonElement.Parse("{}");
}
