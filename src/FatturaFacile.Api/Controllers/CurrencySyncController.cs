// <copyright file="CurrencySyncController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Treasury;
using FatturaFacile.Application.Currencies.Sync;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The manual "update now" of the exchange rates and the history of its runs, module "currencies" (Laravel "CurrencySyncController").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/currencies")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CurrencySyncController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Updates the exchange rates now: a run per provider (ecb, snb, estv; ecb and snb by default). 409 when a provider is already queued
    /// or running. A failed run keeps no rate and is recorded with its error. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The optional providers.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>202 with the runs.</returns>
    [HttpPost("rates/sync", Name = "currencies.rates.sync")]
    [ModuleAccess(CurrencyRatesController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RateSyncResultDto>>(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Sync([FromBody] JsonElement? body, [FromServices] IValidator<RequestRateSyncCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TreasuryCurrencyPayload.SyncAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.currency_sync_queued", "Exchange rate update started", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status202Accepted, ApiResponse.Success(result, message));
    }

    /// <summary>Lists the runs of the rate providers, the latest first (grid protocol).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of runs.</returns>
    [HttpGet("sync-runs", Name = "currencies.sync-runs.index")]
    [ModuleAccess(CurrencyRatesController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ExchangeRateSyncRunDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Runs(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListSyncRunsQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("treasury.messages.currency_sync_runs", "Synchronisation runs", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }
}
