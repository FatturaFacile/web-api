// <copyright file="TreasuryMovementsController.cs" company="Fattura Facile">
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
using FatturaFacile.Application.Treasury.Balances;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Application.Treasury.Iban;
using FatturaFacile.Application.Treasury.Movements;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The balances of the bank accounts, the internal transfers and the movements the treasury posted, and the IBAN check, module
/// "treasury" (Laravel "TreasuryBalanceController::balances", "TreasuryMovementController" and "OpenBankingController::checkIban").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/treasury")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class TreasuryMovementsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that guards the endpoints.</summary>
    public const string Module = BankStatementsController.Module;

    /// <summary>
    /// Shows the balance of every active bank account on a day: in the books, on the latest statement, in the bank snapshot, and the
    /// running balance.
    /// </summary>
    /// <param name="date">The day (yyyy-MM-dd); today when not sent.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>One balance per account.</returns>
    [HttpGet("balances", Name = "treasury.balances")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<BankAccountBalanceDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Balances([FromQuery(Name = "date")] string? date, CancellationToken cancellationToken)
    {
        var balances = await mediator.Send(new GetBankBalancesQuery(date), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.bank_balances_retrieved", "Bank balances", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(balances, message));
    }

    /// <summary>Lists the transfers, bank fees and interest the treasury posted, the latest day first.</summary>
    /// <param name="movementType">The type to keep (transfer, bank_fee, interest_income or interest_expense).</param>
    /// <param name="bankAccountId">The bank account to keep, as the paying or the receiving one.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of movements, or the distinct values of a column.</returns>
    [HttpGet("movements", Name = "treasury.movements.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<TreasuryMovementDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Movements(
        [FromQuery(Name = "movement_type")] string? movementType,
        [FromQuery(Name = "bank_account_id")] string? bankAccountId,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListTreasuryMovementsQuery(GridRequestReader.Read(Request.Query), movementType, bankAccountId), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("treasury.messages.bank_movements_retrieved", "Treasury bank movements", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Moves money between two active bank accounts of the company in the same currency: one journal entry between their ledger accounts,
    /// and the balances of both accounts move. The client key makes a retry return the transfer already recorded (200 instead of 201).
    /// </summary>
    /// <param name="body">The transfer.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the movement, or 200 when the client key was recorded before.</returns>
    [HttpPost("transfers", Name = "treasury.transfers.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TreasuryMovementDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType<ApiResponse<TreasuryMovementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Transfer([FromBody] JsonElement body, [FromServices] IValidator<TransferBankFundsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TreasuryPayload.TransferAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.transfer_posted", "Transfer posted", cancellationToken).ConfigureAwait(false);
        return result.Created
            ? StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result.Movement, message))
            : Ok(ApiResponse.Success(result.Movement, message));
    }

    /// <summary>
    /// Checks an IBAN: the format, the country, the length for the country and the mod-97 checksum, and says why it fails.
    /// </summary>
    /// <param name="body">The IBAN.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The verdict.</returns>
    [HttpPost("iban/check", Name = "treasury.iban.check")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IbanCheckDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CheckIban([FromBody] JsonElement body, [FromServices] IValidator<CheckIbanQuery> validator, CancellationToken cancellationToken)
    {
        var query = await TreasuryPayload.CheckIbanAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var verdict = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.iban_checked", "IBAN checked", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(verdict, message));
    }
}
