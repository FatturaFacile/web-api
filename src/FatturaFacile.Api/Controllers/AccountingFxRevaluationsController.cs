// <copyright file="AccountingFxRevaluationsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Treasury;
using FatturaFacile.Application.Currencies.Revaluations;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The period-end revaluation of the foreign currency positions, module "ledger" (Laravel "FxRevaluationController"): simulate, inspect,
/// post (once) and reverse. Reads need the read level of the module, the other routes the write level.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/accounting/fx-revaluations")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AccountingFxRevaluationsController(ISender mediator, ResourceMessages messages) : ControllerBase
{

    /// <summary>Lists the revaluations, the latest period first (grid protocol).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of revaluations.</returns>
    [HttpGet(Name = "accounting.fx-revaluations.index")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CurrencyFxRevaluationDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCurrencyFxRevaluationsQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("treasury.messages.fx_revaluations_retrieved", "Revaluations", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Values the positions at a period end and keeps the result as a draft; nothing is posted. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The period end, the period type and the optional currencies.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the draft and its lines.</returns>
    [HttpPost(Name = "accounting.fx-revaluations.store")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CurrencyFxRevaluationDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SimulateFxRevaluationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TreasuryCurrencyPayload.SimulateAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.fx_revaluation_simulated", "Revaluation simulated", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Gives a revaluation with its lines.</summary>
    /// <param name="id">The revaluation id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The revaluation.</returns>
    [HttpGet("{id:guid}", Name = "accounting.fx-revaluations.show")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<CurrencyFxRevaluationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetFxRevaluationQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.fx_revaluation", "Revaluation", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Posts a draft to the ledger, once. The "Idempotency-Key" header (8 to 100 characters) is required: the same key on a posted
    /// revaluation answers it again, another key is a conflict.
    /// </summary>
    /// <param name="id">The revaluation id.</param>
    /// <param name="idempotencyKey">The key.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The posted revaluation.</returns>
    [HttpPost("{id:guid}/post", Name = "accounting.fx-revaluations.post")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CurrencyFxRevaluationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Post(Guid id, [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey, [FromServices] IValidator<PostFxRevaluationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TreasuryCurrencyPayload.PostAsync(id, idempotencyKey, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.fx_revaluation_posted", "Revaluation posted", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Reverses a posted revaluation on the first day of the next period, or on a given later day. A reversed revaluation answers as it
    /// is; a draft cannot be reversed (409). Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The revaluation id.</param>
    /// <param name="body">The optional reversal date.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reversed revaluation.</returns>
    [HttpPost("{id:guid}/reverse", Name = "accounting.fx-revaluations.reverse")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CurrencyFxRevaluationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reverse(Guid id, [FromBody] JsonElement? body, [FromServices] IValidator<ReverseFxRevaluationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TreasuryCurrencyPayload.ReverseAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.fx_revaluation_reversed", "Revaluation reversed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
