// <copyright file="TreasuryCashForecastsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Treasury;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Treasury.CashForecasts;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The stored cash forecasts, module "treasury" (Laravel "CashForecastController"): generate a forecast, list and show them, evaluate
/// their funding deficit.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/treasury/cash-forecasts")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class TreasuryCashForecastsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that guards the endpoints.</summary>
    public const string Module = TreasuryMovementsController.Module;

    /// <summary>Lists the cash forecasts, the latest calculation date first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of forecasts, or the distinct values of a column.</returns>
    [HttpGet("", Name = "treasury.cash-forecasts.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CashForecastDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCashForecastsQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("treasury.messages.cash_forecasts_retrieved", "Cash forecasts", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Generates and stores a cash forecast for a scenario, a horizon (30, 60, 90, 180 or 360 days) and a calculation date, from the open
    /// invoices due in the horizon. The body may be empty. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The scenario, the horizon and the calculation date, all optional.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the forecast.</returns>
    [HttpPost("generate", Name = "treasury.cash-forecasts.generate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CashForecastDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Generate(
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<GenerateCashForecastCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await TreasuryPayload.GenerateCashForecastAsync(JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var forecast = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.cash_forecast_generated", "Cash forecast generated", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(forecast, message));
    }

    /// <summary>Shows a cash forecast with its lines.</summary>
    /// <param name="id">The forecast.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The forecast and its lines.</returns>
    [HttpGet("{id:guid}", Name = "treasury.cash-forecasts.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CashForecastDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var forecast = await mediator.Send(new GetCashForecastQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.cash_forecast_retrieved", "Cash forecast", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(forecast, message));
    }

    /// <summary>
    /// Evaluates the funding deficit of a forecast from its lines and stores the totals on it: repeating it changes nothing.
    /// </summary>
    /// <param name="id">The forecast.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The evaluation.</returns>
    [HttpGet("{id:guid}/evaluate-deficits", Name = "treasury.cash-forecasts.evaluate-deficits")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CashForecastDeficitDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> EvaluateDeficits(Guid id, CancellationToken cancellationToken)
    {
        var evaluation = await mediator.Send(new EvaluateCashForecastDeficitsCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.cash_forecast_deficits_evaluated", "Cash forecast deficits evaluated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(evaluation, message));
    }
}
