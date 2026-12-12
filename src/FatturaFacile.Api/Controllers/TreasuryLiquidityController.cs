// <copyright file="TreasuryLiquidityController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Treasury;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Treasury.Liquidity;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The liquidity management of the treasury, module "treasury" (Laravel "LiquidityController"): the working capital, the sweep of a cash
/// pool and the transfer of funds between two bank accounts of the group.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/treasury/liquidity")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class TreasuryLiquidityController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that guards the endpoints.</summary>
    public const string Module = TreasuryMovementsController.Module;

    /// <summary>
    /// Calculates the working capital of the tenant at a day from the treasury KPIs of the last 365 days, and stores it: one metric per day,
    /// recalculated each time it is asked for.
    /// </summary>
    /// <param name="metricDate">The day (yyyy-MM-dd), today when left out.</param>
    /// <param name="companyId">The company to record on the metric.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The working capital.</returns>
    [HttpGet("working-capital", Name = "treasury.liquidity.working-capital")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<WorkingCapitalDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> WorkingCapital(
        [FromQuery(Name = "metric_date")] string? metricDate,
        [FromQuery(Name = "company_id")] string? companyId,
        CancellationToken cancellationToken)
    {
        var metric = await mediator.Send(new CalculateWorkingCapitalCommand(metricDate, companyId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.working_capital_retrieved", "Working capital", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(metric, message));
    }

    /// <summary>
    /// Executes the cash concentration of a pool: every other active bank account of the same currency sends what exceeds the floor of the
    /// pool to its header account. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="poolId">The cash pool.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The transfers made.</returns>
    [HttpPost("pools/{poolId:guid}/sweep", Name = "treasury.liquidity.pools.sweep")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CashPoolSweepDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Sweep(Guid poolId, CancellationToken cancellationToken)
    {
        var sweep = await mediator.Send(new SweepCashPoolCommand(poolId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.cash_pool_swept", "Cash pool concentration sweep executed successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(sweep, message));
    }

    /// <summary>
    /// Transfers funds between two bank accounts of the group. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The transfer.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the transfer.</returns>
    [HttpPost("intercompany-transfer", Name = "treasury.liquidity.intercompany-transfer")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IntercompanyFundingDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> IntercompanyTransfer([FromBody] JsonElement body, [FromServices] IValidator<IntercompanyTransferCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TreasuryCollectionsPayload.IntercompanyTransferAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var funding = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.intercompany_transfer_created", "Intercompany transfer executed", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(funding, message));
    }
}
