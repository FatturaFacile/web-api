// <copyright file="TreasuryBankAccountsController.cs" company="Fattura Facile">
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
using FatturaFacile.Application.Treasury.BankAccounts;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Application.Treasury.Movements;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The bank accounts of the company, module "treasury" (Laravel "BankAccountController", "TreasuryBalanceController::history" and
/// "TreasuryMovementController::charge"): the list, the opening of an account, one account, its change and deletion, its balance day by
/// day, and the bank fees and interest booked on it.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/treasury/bank-accounts")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class TreasuryBankAccountsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that guards the endpoints.</summary>
    public const string Module = BankStatementsController.Module;

    /// <summary>Lists the bank accounts, by currency and bank name.</summary>
    /// <param name="currency">The currency to keep.</param>
    /// <param name="isActive">The active flag to keep.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of bank accounts, or the distinct values of a column.</returns>
    [HttpGet("", Name = "treasury.bank-accounts.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<BankAccountDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "currency")] string? currency,
        [FromQuery(Name = "is_active")] string? isActive,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListBankAccountsQuery(GridRequestReader.Read(Request.Query), currency, isActive), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("treasury.messages.bank_accounts_retrieved", "Bank accounts", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Opens a bank account. The IBAN (checked, and unique in the company) and the currency cannot be changed afterwards; the account opens
    /// active and its balances start at "opening_balance". Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The bank account.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the bank account.</returns>
    [HttpPost("", Name = "treasury.bank-accounts.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BankAccountDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateBankAccountCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TreasuryPayload.CreateBankAccountAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var account = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.bank_account_created", "Bank account created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(account, message));
    }

    /// <summary>Shows a bank account.</summary>
    /// <param name="id">The bank account.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bank account as it is now.</returns>
    [HttpGet("{id:guid}", Name = "treasury.bank-accounts.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<BankAccountDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var account = await mediator.Send(new GetBankAccountQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.bank_account_retrieved", "Bank account retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(account, message));
    }

    /// <summary>
    /// Changes a bank account: the fields not sent stay as they are, and the IBAN, the currency and the opening balance cannot be sent.
    /// Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The bank account.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bank account as it is now.</returns>
    [HttpPut("{id:guid}", Name = "treasury.bank-accounts.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BankAccountDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateBankAccountCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TreasuryPayload.UpdateBankAccountAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var account = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.bank_account_updated", "Bank account updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(account, message));
    }

    /// <summary>Deletes a bank account (soft delete). Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The bank account.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The confirmation message.</returns>
    [HttpDelete("{id:guid}", Name = "treasury.bank-accounts.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteBankAccountCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.bank_account_deleted", "Bank account soft deleted successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>
    /// Shows the balance of a bank account day by day over at most a year: the postings of each day on its ledger account and the
    /// balance, the opening balance, and the balances on the last day. The period defaults to the month of "to_date" (today).
    /// </summary>
    /// <param name="id">The bank account.</param>
    /// <param name="fromDate">The first day (yyyy-MM-dd).</param>
    /// <param name="toDate">The last day (yyyy-MM-dd).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The balance history.</returns>
    [HttpGet("{id:guid}/balances", Name = "treasury.bank-accounts.balances")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<BankBalanceHistoryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Balances(
        Guid id,
        [FromQuery(Name = "from_date")] string? fromDate,
        [FromQuery(Name = "to_date")] string? toDate,
        CancellationToken cancellationToken)
    {
        var history = await mediator.Send(new GetBankAccountBalanceHistoryQuery(id, fromDate, toDate), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.bank_balance_history_retrieved", "Bank account balance history", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(history, message));
    }

    /// <summary>
    /// Books a bank fee, interest income or interest expense on a bank account: one journal entry against the bank, and the balances of
    /// the account move. The client key makes a retry return the movement already recorded (200 instead of 201).
    /// </summary>
    /// <param name="id">The bank account.</param>
    /// <param name="body">The charge.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the movement, or 200 when the client key was recorded before.</returns>
    [HttpPost("{id:guid}/charges", Name = "treasury.bank-accounts.charges")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TreasuryMovementDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType<ApiResponse<TreasuryMovementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Charge(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<PostBankChargeCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TreasuryPayload.ChargeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.bank_movement_posted", "Bank movement posted", cancellationToken).ConfigureAwait(false);
        return result.Created
            ? StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result.Movement, message))
            : Ok(ApiResponse.Success(result.Movement, message));
    }
}
