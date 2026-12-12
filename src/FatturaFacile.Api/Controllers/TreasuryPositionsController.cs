// <copyright file="TreasuryPositionsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Treasury.Positions;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The cash position of the company, module "treasury" (Laravel "CashPositionController" and "TreasuryBalanceController::position"):
/// the bank accounts right now, the cash the company can use, and the bank accounts with the cash registers.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/treasury/positions")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class TreasuryPositionsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that guards the endpoints.</summary>
    public const string Module = TreasuryMovementsController.Module;

    /// <summary>Shows the cash of the active bank accounts right now, by currency, with the totals of the euro accounts.</summary>
    /// <param name="companyId">The company filter, echoed back.</param>
    /// <param name="currency">The currency to keep.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The position.</returns>
    [HttpGet("intraday", Name = "treasury.positions.intraday")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IntradayPositionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Intraday([FromQuery(Name = "company_id")] string? companyId, [FromQuery(Name = "currency")] string? currency, CancellationToken cancellationToken)
    {
        var position = await mediator.Send(new GetIntradayPositionQuery(companyId, currency), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.intraday_position_retrieved", "Intraday cash position", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(position, message));
    }

    /// <summary>Shows the cash the company can use: the accounts in credit, the cash blocked and the overdrafts.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The buffer.</returns>
    [HttpGet("buffer", Name = "treasury.positions.buffer")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<LiquidityBufferDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Buffer(CancellationToken cancellationToken)
    {
        var buffer = await mediator.Send(new GetLiquidityBufferQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.liquidity_buffer_retrieved", "Liquidity buffer", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(buffer, message));
    }

    /// <summary>Shows the cash of the active bank accounts and cash registers, with the totals by currency.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The position.</returns>
    [HttpGet("cash", Name = "treasury.positions.cash")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CashPositionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Cash(CancellationToken cancellationToken)
    {
        var position = await mediator.Send(new GetCashPositionQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.cash_position_retrieved", "Cash position", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(position, message));
    }
}
