// <copyright file="LedgerFinancialStatementsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Ledger.Reports;
using FatturaFacile.Application.Ledger.Statements;
using FatturaFacile.Application.Ledger.SwissAnhang;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The financial statements (Laravel "FinancialStatementController" and "FinancialAnalysisController", module "ledger"): the trial
/// balance, income statement, balance sheet and cash flow preparation of a fiscal period; the cash flow statement, comparative
/// statements, ratios and reclassified statement of a fiscal year; and the Swiss notes (Anhang). Reading needs the read level of the
/// module, saving the notes the write level.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GeneralLedgerModule.Route + "/financial-statements")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class LedgerFinancialStatementsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Reads the balance sheet at the end of a fiscal period ("fiscal_period_id", "presentation_currency").
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The balance sheet.</returns>
    [HttpGet("balance-sheet", Name = "general-ledger.financial-statements.balance-sheet")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<BalanceSheetReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> BalanceSheet(CancellationToken cancellationToken)
    {
        var report = await mediator.Send(FinancialStatementRequest.ReadBalanceSheet(Request.Query), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(report));
    }

    /// <summary>
    /// Reads the cash flow preparation of a fiscal period ("fiscal_period_id", "presentation_currency").
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The cash flow preparation.</returns>
    [HttpGet("cash-flow", Name = "general-ledger.financial-statements.cash-flow")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<CashFlowDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CashFlow(CancellationToken cancellationToken)
    {
        var report = await mediator.Send(FinancialStatementRequest.ReadCashFlowPreparation(Request.Query), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(report));
    }

    /// <summary>
    /// Reads the cash flow statement of a fiscal year ("fiscal_year_id").
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The cash flow statement.</returns>
    [HttpGet("cash-flow-statement", Name = "general-ledger.financial-statements.cash-flow-statement")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<CashFlowDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CashFlowStatement(CancellationToken cancellationToken)
    {
        var report = await mediator.Send(FinancialStatementRequest.ReadCashFlowStatement(Request.Query), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(report));
    }

    /// <summary>
    /// Reads the income statement and balance sheet of a fiscal year next to those of the year before ("fiscal_year_id").
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The comparative statements.</returns>
    [HttpGet("comparative", Name = "general-ledger.financial-statements.comparative")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<ComparativeStatementsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Comparative(CancellationToken cancellationToken)
    {
        var report = await mediator.Send(FinancialStatementRequest.ReadComparative(Request.Query), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(report));
    }

    /// <summary>
    /// Reads the income statement of a fiscal period ("fiscal_period_id", "presentation_currency").
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The income statement.</returns>
    [HttpGet("income-statement", Name = "general-ledger.financial-statements.income-statement")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<IncomeStatementReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> IncomeStatement(CancellationToken cancellationToken)
    {
        var report = await mediator.Send(FinancialStatementRequest.ReadIncomeStatement(Request.Query), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(report));
    }

    /// <summary>
    /// Reads the financial ratios of a fiscal year ("fiscal_year_id").
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ratios.</returns>
    [HttpGet("ratios", Name = "general-ledger.financial-statements.ratios")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<FinancialRatiosDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Ratios(CancellationToken cancellationToken)
    {
        var report = await mediator.Send(FinancialStatementRequest.ReadRatios(Request.Query), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(report));
    }

    /// <summary>
    /// Reads a fiscal year laid out by a statement scheme ("scheme_id", "fiscal_year_id").
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reclassified statement.</returns>
    [HttpGet("reclassified", Name = "general-ledger.financial-statements.reclassified")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<ReclassifiedStatementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reclassified(CancellationToken cancellationToken)
    {
        var report = await mediator.Send(FinancialStatementRequest.ReadReclassified(Request.Query), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(report));
    }

    /// <summary>
    /// Reads the notes (Anhang) of the annual accounts of a fiscal year; a year without saved notes shows the defaults.
    /// </summary>
    /// <param name="fiscalYearId">The fiscal year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The notes.</returns>
    [HttpGet("swiss-anhang/{fiscalYearId:guid}", Name = "general-ledger.financial-statements.swiss-anhang.show")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<SwissAnhangDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ShowSwissAnhang(Guid fiscalYearId, CancellationToken cancellationToken)
    {
        var notes = await mediator.Send(new GetSwissAnhangQuery(fiscalYearId), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(notes));
    }

    /// <summary>
    /// Saves the notes (Anhang) of a fiscal year: the first save creates them, then only the fields that are sent change. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="fiscalYearId">The fiscal year.</param>
    /// <param name="body">The fields of the notes.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The notes as they are now.</returns>
    [HttpPut("swiss-anhang/{fiscalYearId:guid}", Name = "general-ledger.financial-statements.swiss-anhang.update")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SwissAnhangDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateSwissAnhang(Guid fiscalYearId, [FromBody] JsonElement body, [FromServices] IValidator<UpdateSwissAnhangCommand> validator, CancellationToken cancellationToken)
    {
        var command = await SwissAnhangPayload.Parse(fiscalYearId, body).EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false);
        var notes = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.swiss_anhang_updated", "Swiss notes updated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(notes, message));
    }

    /// <summary>
    /// Reads the trial balance of a fiscal period ("fiscal_period_id", "presentation_currency").
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The trial balance.</returns>
    [HttpGet("trial-balance", Name = "general-ledger.financial-statements.trial-balance")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<TrialBalanceReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> TrialBalance(CancellationToken cancellationToken)
    {
        var report = await mediator.Send(FinancialStatementRequest.ReadTrialBalance(Request.Query), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(report));
    }
}
