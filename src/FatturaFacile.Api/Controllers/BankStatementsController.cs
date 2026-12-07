// <copyright file="BankStatementsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Banking;
using FatturaFacile.Api.Grid;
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
/// The bank statements of the company and the reconciliation of their lines (Laravel "BankStatementController", module
/// "treasury"): import a camt.053 or camt.054 file, review the lines, match them to invoices or file them under a category, and
/// undo it.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/banking/statements")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class BankStatementsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// The module key of the treasury, which holds the banking endpoints.
    /// </summary>
    public const string Module = "treasury";

    /// <summary>
    /// Lists the statements ("status", "source_format" and "iban" filters, grid protocol), newest first.
    /// </summary>
    /// <param name="status">The status filter.</param>
    /// <param name="sourceFormat">The source format filter.</param>
    /// <param name="iban">The IBAN filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("", Name = "banking.statements.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<BankStatementDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index([FromQuery] string? status, [FromQuery(Name = "source_format")] string? sourceFormat, [FromQuery] string? iban, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListBankStatementsQuery(GridRequestReader.Read(Request.Query), status, sourceFormat, iban), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("banking.messages.statements_listed", "Bank statements retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Imports a camt.053 or camt.054 file ("file", an ".xml", ".txt" or ".cbi" file of at most 10 MB; "auto_reconcile" defaults to
    /// true). Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="file">The statement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The statement with its lines.</returns>
    [HttpPost("import", Name = "banking.statements.import")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
    [ProducesResponseType<ApiResponse<BankStatementDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Import(IFormFile? file, CancellationToken cancellationToken)
    {
        var content = file is null ? null : await StatementUpload.ReadAsync(file, cancellationToken).ConfigureAwait(false);
        var created = await mediator.Send(new ImportBankStatementCommand(file?.FileName, content, StatementUpload.ReadAutoReconcile(Request)), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("banking.messages.statement_imported", "Bank statement imported successfully", cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("banking.statements.show", new { id = created.Id, version = "1" }, ApiResponse.Success(created, message));
    }

    /// <summary>
    /// Categorises a line that pays no invoice. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="lineId">The line.</param>
    /// <param name="body">The category, the ledger account code and the notes.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The categorised line.</returns>
    [HttpPost("lines/{lineId:guid}/categorize", Name = "banking.statements.lines.categorize")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BankStatementLineDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Categorize(Guid lineId, [FromBody] JsonElement body, [FromServices] IValidator<CategorizeBankLineCommand> validator, CancellationToken cancellationToken)
    {
        var payload = CategorizeBankLinePayload.Parse(body);
        var line = await mediator.Send(await payload.EnsureTypesAsync(lineId, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("banking.messages.line_categorized", "Line categorized successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(line, message));
    }

    /// <summary>
    /// Matches a line to a customer (credit) or supplier (debit) invoice. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="lineId">The line.</param>
    /// <param name="body">The invoice and the difference handling.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The matched line.</returns>
    [HttpPost("lines/{lineId:guid}/manual-match", Name = "banking.statements.lines.manual-match")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BankStatementLineDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ManualMatch(Guid lineId, [FromBody] JsonElement body, [FromServices] IValidator<MatchBankLineCommand> validator, CancellationToken cancellationToken)
    {
        var payload = MatchBankLinePayload.Parse(body);
        var line = await mediator.Send(await payload.EnsureTypesAsync(lineId, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("banking.messages.line_matched", "Line matched successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(line, message));
    }

    /// <summary>
    /// Undoes the reconciliation of a line: its payments are removed and their ledger entries reversed. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="lineId">The line.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The open line.</returns>
    [HttpPost("lines/{lineId:guid}/unmatch", Name = "banking.statements.lines.unmatch")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BankStatementLineDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Unmatch(Guid lineId, CancellationToken cancellationToken)
    {
        var line = await mediator.Send(new UnmatchBankLineCommand(lineId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("banking.messages.line_unmatched", "Line unmatched successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(line, message));
    }

    /// <summary>
    /// Gets a statement with its lines.
    /// </summary>
    /// <param name="id">The statement identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The requested statement.</returns>
    [HttpGet("{id:guid}", Name = "banking.statements.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<BankStatementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var statement = await mediator.Send(new GetBankStatementQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("banking.messages.statement_retrieved", "Bank statement retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(statement, message));
    }

    /// <summary>
    /// Reconciles the open lines of a statement automatically. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The statement identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The statement with its lines.</returns>
    [HttpPost("{id:guid}/reconcile", Name = "banking.statements.reconcile")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BankStatementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Reconcile(Guid id, CancellationToken cancellationToken)
    {
        var statement = await mediator.Send(new ReconcileBankStatementCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("banking.messages.statement_reconciled", "Bank statement reconciled successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(statement, message));
    }
}
