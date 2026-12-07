// <copyright file="BankReconciliationController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Banking;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Banking.Statements;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The reconciliation worklists of the bank statement lines (Laravel "Iso20022Controller@transactions",
/// "Iso20022HubController@exceptions" and "BankStatementController@manualMatch", module "treasury").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/banking/reconciliation")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class BankReconciliationController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the statement lines ("status" unmatched by default, matched or all; "direction", "statement_id", "search", "page" and
    /// "per_page" filters).
    /// </summary>
    /// <param name="status">The status filter.</param>
    /// <param name="direction">The direction filter.</param>
    /// <param name="statementId">The statement filter.</param>
    /// <param name="search">The search text.</param>
    /// <param name="page">The page.</param>
    /// <param name="perPage">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page of lines.</returns>
    [HttpGet("transactions", Name = "banking.reconciliation.transactions")]
    [ModuleAccess(BankStatementsController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<BankStatementLineDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Transactions(
        [FromQuery] string? status,
        [FromQuery] string? direction,
        [FromQuery(Name = "statement_id")] string? statementId,
        [FromQuery] string? search,
        [FromQuery] string? page,
        [FromQuery(Name = "per_page")] string? perPage,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListReconciliationTransactionsQuery(status, direction, statementId, search, page, perPage), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("banking.messages.transactions_listed", "Bank transactions retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result, message));
    }

    /// <summary>
    /// Lists the open lines with their exception code ("code", "direction", "statement_id", "search", "page" and "per_page"
    /// filters).
    /// </summary>
    /// <param name="code">The exception code filter.</param>
    /// <param name="direction">The direction filter.</param>
    /// <param name="statementId">The statement filter.</param>
    /// <param name="search">The search text.</param>
    /// <param name="page">The page.</param>
    /// <param name="perPage">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page of lines.</returns>
    [HttpGet("exceptions", Name = "banking.reconciliation.exceptions")]
    [ModuleAccess(BankStatementsController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<BankStatementLineDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Exceptions(
        [FromQuery] string? code,
        [FromQuery] string? direction,
        [FromQuery(Name = "statement_id")] string? statementId,
        [FromQuery] string? search,
        [FromQuery] string? page,
        [FromQuery(Name = "per_page")] string? perPage,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListReconciliationExceptionsQuery(code, direction, statementId, search, page, perPage), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("banking.messages.exceptions_listed", "Reconciliation exceptions retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result, message));
    }

    /// <summary>
    /// Matches a line to a customer (credit) or supplier (debit) invoice, like "statements/lines/{lineId}/manual-match". Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="lineId">The line.</param>
    /// <param name="body">The invoice and the difference handling.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The matched line.</returns>
    [HttpPost("transactions/{lineId:guid}/match", Name = "banking.reconciliation.transactions.match")]
    [ModuleAccess(BankStatementsController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BankStatementLineDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Match(Guid lineId, [FromBody] JsonElement body, [FromServices] IValidator<MatchBankLineCommand> validator, CancellationToken cancellationToken)
    {
        var payload = MatchBankLinePayload.Parse(body);
        var line = await mediator.Send(await payload.EnsureTypesAsync(lineId, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("banking.messages.line_matched", "Line matched successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(line, message));
    }
}
