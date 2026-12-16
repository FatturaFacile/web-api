// <copyright file="FxHedgingSecuritiesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.FxHedging;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.FxHedging.Securities;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The securities and liquidity investment portfolio (dossier titoli): positions, ledger movements, revaluation and KPIs, module "treasury".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/fx-hedging/securities")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class FxHedgingSecuritiesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = FxHedgingController.Module;

    /// <summary>Gets the KPIs of the portfolio: market value, accrued coupon (rateo), unrealised result and yield. Query: as_of.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The overview per currency, per asset class and in the reporting currency.</returns>
    [HttpGet("overview", Name = "fx-hedging.securities.overview")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<SecuritiesOverviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Overview(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(FxHedgingPayload.OverviewQuery(Request.Query), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fx_hedging.messages.loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Revalues the open positions in one batch: market prices, accrued coupon and unrealised result. A price for a position that is not open is
    /// refused. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of positions revalued and the overview after it.</returns>
    [HttpPost("revalue", Name = "fx-hedging.securities.revalue")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RevalueResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Revalue([FromBody] JsonElement body, [FromServices] IValidator<RevaluePortfolioCommand> validator, CancellationToken cancellationToken)
    {
        var command = await FxHedgingPayload.RevalueAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fx_hedging.messages.portfolio_revalued", "The portfolio was revalued.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the positions by asset class and name. Query filters: asset_class, status, currency and search (name or ISIN).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of positions, or the distinct values of a column.</returns>
    [HttpGet("holdings", Name = "fx-hedging.securities.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<HoldingDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = new ListHoldingsQuery(GridRequestReader.Read(Request.Query), FxHedgingPayload.HoldingFilter(Request.Query));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("fx_hedging.messages.listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Registers a security (ISIN) of the portfolio. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The position.</returns>
    [HttpPost("holdings", Name = "fx-hedging.securities.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<HoldingDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateHoldingCommand> validator, CancellationToken cancellationToken)
    {
        var command = await FxHedgingPayload.HoldingAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fx_hedging.messages.holding_saved", "The position was saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Shows a position.</summary>
    /// <param name="id">The position.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The position that was found.</returns>
    [HttpGet("holdings/{id:guid}", Name = "fx-hedging.securities.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<HoldingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetHoldingQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fx_hedging.messages.loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Changes the master data of a position; the fields that are not sent keep their value. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The position.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The position with its valuation recomputed.</returns>
    [HttpPut("holdings/{id:guid}", Name = "fx-hedging.securities.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<HoldingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateHoldingCommand> validator, CancellationToken cancellationToken)
    {
        var command = await FxHedgingPayload.HoldingChangeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fx_hedging.messages.holding_saved", "The position was saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the ledger of a position (purchases, sales, coupons, redemptions and year-end valuations), the latest first.</summary>
    /// <param name="id">The position.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The movements.</returns>
    [HttpGet("holdings/{id:guid}/transactions", Name = "fx-hedging.securities.transactions")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<TransactionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Transactions(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListTransactionsQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fx_hedging.messages.listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Records a movement of the securities ledger. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The position.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The movement and the position after it.</returns>
    [HttpPost("holdings/{id:guid}/transactions", Name = "fx-hedging.securities.record")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RecordTransactionResultDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Record(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RecordTransactionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await FxHedgingPayload.TransactionAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fx_hedging.messages.transaction_recorded", "The movement was recorded.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }
}
