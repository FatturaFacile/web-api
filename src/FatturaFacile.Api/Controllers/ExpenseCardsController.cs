// <copyright file="ExpenseCardsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.ExpenseManagement;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ExpenseManagement;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The corporate cards of the company: their statements and the matching of the statement lines to expense lines.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/expense-management")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ExpenseCardsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "expense_management";
    private const string DefaultStatus = "unmatched";

    /// <summary>Lists the active corporate cards (managers).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("card-accounts", Name = "expense-management.card-accounts")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ExpenseCardAccountDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Accounts(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCardAccountsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("expense_management.message.listed", "Expense data loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the corporate card statement lines, latest first (managers); status defaults to "unmatched", an empty status lists every line, card_account_id narrows to a card.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("card-transactions", Name = "expense-management.card-transactions.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ExpenseCardTransactionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Transactions(CancellationToken cancellationToken)
    {
        var status = Has("status") ? Raw("status") : DefaultStatus;
        var query = new ListCardTransactionsQuery(GridRequestReader.Read(Request.Query), status, QueryGuids.Read(Raw("card_account_id")));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("expense_management.message.listed", "Expense data loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Imports the lines of a card statement (owners, administrators, accountants or expense_management.settle); a line already imported is not imported twice. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("card-transactions/import", Name = "expense-management.card-transactions.import")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ExpenseCardTransactionDto>>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Import([FromBody] JsonElement body, [FromServices] IValidator<ImportCardTransactionsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ExpensePayload.ImportAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("expense_management.message.saved", "Saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Matches, splits, unmatches, ignores or disputes a card statement line (owners, administrators, accountants or expense_management.settle).</summary>
    /// <param name="id">The statement line.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("card-transactions/{id:guid}/reconcile", Name = "expense-management.card-transactions.reconcile")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ExpenseCardTransactionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reconcile(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ReconcileCardTransactionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ExpensePayload.ReconcileAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("expense_management.message.saved", "Saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private bool Has(string key) => Request.Query.ContainsKey(key);

    private string Raw(string key) => Request.Query[key].ToString();
}
