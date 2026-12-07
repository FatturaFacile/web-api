// <copyright file="LedgerBudgetsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Ledger.Budgets;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The budgets of the general ledger (Laravel "LedgerBudgetController", module "ledger"): versioned budget plans by account, cost
/// center and period, their approval, the comparison with the actual postings and the rolling forecast. Reads need the read level of
/// the module, every change the write level. Send an "Idempotency-Key" header to make retries of the writes safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GeneralLedgerModule.Route + "/budgets")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class LedgerBudgetsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const int DefaultPerPage = 1000;

    /// <summary>
    /// Lists the budgets without their lines ("fiscal_year_id", grid protocol).
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet(Name = "general-ledger.budgets.index")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<LedgerBudgetDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = BudgetPayload.ReadList(Request.Query, GridRequestReader.Read(Request.Query, DefaultPerPage));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return result.IsValues ? Ok(ApiResponse.Values(result.Values!)) : Ok(ApiResponse.Paged(result.Page!));
    }

    /// <summary>
    /// Creates the first version of a budget.
    /// </summary>
    /// <param name="body">The fiscal year, the name and the notes.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The budget that was created.</returns>
    [HttpPost(Name = "general-ledger.budgets.store")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LedgerBudgetDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateLedgerBudgetCommand> validator, CancellationToken cancellationToken)
    {
        var command = await BudgetPayload.ReadStoreAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var budget = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.budget_created", "Budget created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(budget, message));
    }

    /// <summary>
    /// Shows a budget with its lines.
    /// </summary>
    /// <param name="id">The budget identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The budget.</returns>
    [HttpGet("{id:guid}", Name = "general-ledger.budgets.show")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<LedgerBudgetDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var budget = await mediator.Send(new GetLedgerBudgetQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(budget));
    }

    /// <summary>
    /// Approves a budget and so locks it; approving an approved budget changes nothing.
    /// </summary>
    /// <param name="id">The budget identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The budget.</returns>
    [HttpPost("{id:guid}/approve", Name = "general-ledger.budgets.approve")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LedgerBudgetDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Approve(Guid id, CancellationToken cancellationToken)
    {
        var budget = await mediator.Send(new ApproveLedgerBudgetCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.budget_approved", "Budget approved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(budget, message));
    }

    /// <summary>
    /// Replaces all the lines of a draft budget.
    /// </summary>
    /// <param name="id">The budget identifier.</param>
    /// <param name="body">The lines.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The budget with its new lines.</returns>
    [HttpPut("{id:guid}/lines", Name = "general-ledger.budgets.lines")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LedgerBudgetDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SetLines(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SetLedgerBudgetLinesCommand> validator, CancellationToken cancellationToken)
    {
        var command = await BudgetPayload.ReadLinesAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var budget = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.budget_lines_saved", "Budget lines saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(budget, message));
    }

    /// <summary>
    /// Copies a budget into a new draft with the next version number.
    /// </summary>
    /// <param name="id">The budget identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new version.</returns>
    [HttpPost("{id:guid}/new-version", Name = "general-ledger.budgets.new-version")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LedgerBudgetDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> NewVersion(Guid id, CancellationToken cancellationToken)
    {
        var budget = await mediator.Send(new NewLedgerBudgetVersionCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.budget_version_created", "Budget version created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(budget, message));
    }

    /// <summary>
    /// Forecasts the year of a budget from the periods that are over ("method" budget or run_rate, "as_of_period" 0 to 12).
    /// </summary>
    /// <param name="id">The budget identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The forecast.</returns>
    [HttpGet("{id:guid}/rolling-forecast", Name = "general-ledger.budgets.rolling-forecast")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<BudgetForecastDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RollingForecast(Guid id, CancellationToken cancellationToken)
    {
        var forecast = await mediator.Send(BudgetPayload.ReadForecast(id, Request.Query), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(forecast));
    }

    /// <summary>
    /// Compares a budget with the actual postings ("period_from", "period_to", "cost_center_id").
    /// </summary>
    /// <param name="id">The budget identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The variance report.</returns>
    [HttpGet("{id:guid}/variance", Name = "general-ledger.budgets.variance")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<BudgetVarianceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Variance(Guid id, CancellationToken cancellationToken)
    {
        var variance = await mediator.Send(BudgetPayload.ReadVariance(id, Request.Query), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(variance));
    }
}
