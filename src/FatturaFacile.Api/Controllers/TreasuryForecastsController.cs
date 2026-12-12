// <copyright file="TreasuryForecastsController.cs" company="Fattura Facile">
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
using FatturaFacile.Application.Treasury.Forecasts;
using FatturaFacile.Application.Treasury.Kpis;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The liquidity forecast of the company, module "treasury" (Laravel "LiquidityForecastController" and "TreasuryKpiController"): the
/// daily forecast under scenarios, the scenarios, the recurring cash items and the KPIs.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/treasury")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class TreasuryForecastsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that guards the endpoints.</summary>
    public const string Module = TreasuryMovementsController.Module;

    /// <summary>
    /// Computes the daily liquidity forecast of one currency for each scenario, from the cash, the open receivables and payables and the
    /// recurring items. Nothing is stored.
    /// </summary>
    /// <param name="horizonDays">The days to cover, 1 to 730, 90 when left out.</param>
    /// <param name="scenarios">The codes of the scenarios to compare, five at most; the baseline when none is sent.</param>
    /// <param name="bracketScenarios">The same codes sent as "scenarios[]", the way Laravel clients send them.</param>
    /// <param name="currency">The currency, the accounting currency of the tenant when left out.</param>
    /// <param name="minimumBalance">The minimum balance to watch.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The forecast of each scenario.</returns>
    [HttpGet("liquidity/forecast", Name = "treasury.liquidity.forecast")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<LiquidityForecastDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Forecast(
        [FromQuery(Name = "horizon_days")] string? horizonDays,
        [FromQuery(Name = "scenarios")] string[]? scenarios,
        [FromQuery(Name = "scenarios[]")] string[]? bracketScenarios,
        [FromQuery(Name = "currency")] string? currency,
        [FromQuery(Name = "minimum_balance")] string? minimumBalance,
        CancellationToken cancellationToken)
    {
        string[] codes = [.. (scenarios ?? []).Concat(bracketScenarios ?? []).Where(code => !string.IsNullOrEmpty(code))];
        var forecast = await mediator.Send(new GetLiquidityForecastQuery(horizonDays, codes, currency, minimumBalance), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.liquidity_forecast_retrieved", "Liquidity forecast", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(forecast, message));
    }

    /// <summary>Lists the forecast scenarios, by code.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of scenarios, or the distinct values of a column.</returns>
    [HttpGet("forecast-scenarios", Name = "treasury.forecast-scenarios.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ForecastScenarioDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Scenarios(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListForecastScenariosQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("treasury.messages.forecast_scenarios_retrieved", "Forecast scenarios", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Creates a scenario: active, not the baseline. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The scenario.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the scenario.</returns>
    [HttpPost("forecast-scenarios", Name = "treasury.forecast-scenarios.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ForecastScenarioDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreScenario([FromBody] JsonElement body, [FromServices] IValidator<CreateForecastScenarioCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TreasuryPayload.CreateForecastScenarioAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var scenario = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.forecast_scenario_created", "Forecast scenario created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(scenario, message));
    }

    /// <summary>Lists the recurring cash items, by next date.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of items, or the distinct values of a column.</returns>
    [HttpGet("recurring-items", Name = "treasury.recurring-items.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RecurringCashItemDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> RecurringItems(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListRecurringCashItemsQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("treasury.messages.recurring_items_retrieved", "Recurring cash items", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Creates a recurring cash item: active. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The item.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the item.</returns>
    [HttpPost("recurring-items", Name = "treasury.recurring-items.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RecurringCashItemDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreRecurringItem([FromBody] JsonElement body, [FromServices] IValidator<CreateRecurringCashItemCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TreasuryPayload.CreateRecurringCashItemAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var item = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.recurring_item_created", "Recurring cash item created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(item, message));
    }

    /// <summary>Deletes a recurring cash item.</summary>
    /// <param name="id">The item.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The confirmation message.</returns>
    [HttpDelete("recurring-items/{id:guid}", Name = "treasury.recurring-items.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DestroyRecurringItem(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteRecurringCashItemCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.recurring_item_deleted", "Recurring cash item deleted", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>
    /// Computes the treasury KPIs of one currency: DSO, DPO, the cash conversion cycle (without the inventory days), the overdue items, the
    /// net liquidity and the quick ratio.
    /// </summary>
    /// <param name="asOfDate">The day, today when left out.</param>
    /// <param name="periodDays">The days of the period that ends on the day, 7 to 730, 365 when left out.</param>
    /// <param name="currency">The currency, the accounting currency of the tenant when left out.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The KPIs.</returns>
    [HttpGet("kpis", Name = "treasury.kpis")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<TreasuryKpisDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Kpis(
        [FromQuery(Name = "as_of_date")] string? asOfDate,
        [FromQuery(Name = "period_days")] string? periodDays,
        [FromQuery(Name = "currency")] string? currency,
        CancellationToken cancellationToken)
    {
        var kpis = await mediator.Send(new GetTreasuryKpisQuery(asOfDate, periodDays, currency), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.kpis_retrieved", "Treasury KPIs", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(kpis, message));
    }
}
