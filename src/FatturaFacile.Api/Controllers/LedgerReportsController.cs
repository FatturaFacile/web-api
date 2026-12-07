// <copyright file="LedgerReportsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Ledger.Reports;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The ledger reports (Laravel "LedgerReportController", module "ledger"): account ledger, trial balance, income statement, balance
/// sheet and the analysis by cost center, profit center or project. They only read, so they need the read level of the module.
/// </summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GeneralLedgerModule.Route + "/reports")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class LedgerReportsController(ISender mediator) : ControllerBase
{
    /// <summary>
    /// Reads the ledger card of an account ("account_id", "from", "to", "page", "per_page", dimensions, "ledger").
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ledger card.</returns>
    [HttpGet("account-ledger", Name = "general-ledger.reports.account-ledger")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<AccountLedgerReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AccountLedger(CancellationToken cancellationToken)
    {
        var report = await mediator.Send(LedgerReportRequest.ReadAccountLedger(Request.Query), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(report));
    }

    /// <summary>
    /// Reads the balance sheet at a date ("as_of", "compare_as_of", "presentation_currency").
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The balance sheet.</returns>
    [HttpGet("balance-sheet", Name = "general-ledger.reports.balance-sheet")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<BalanceSheetReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> BalanceSheet(CancellationToken cancellationToken)
    {
        var report = await mediator.Send(LedgerReportRequest.ReadBalanceSheet(Request.Query), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(report));
    }

    /// <summary>
    /// Reads the income statement by cost center, profit center or project ("dimension", "from", "to").
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The analysis.</returns>
    [HttpGet("dimensions", Name = "general-ledger.reports.dimensions")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<DimensionReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Dimensions(CancellationToken cancellationToken)
    {
        var report = await mediator.Send(LedgerReportRequest.ReadDimensions(Request.Query), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(report));
    }

    /// <summary>
    /// Reads the income statement of a range of dates ("from", "to", comparison range, dimensions, "ledger", "presentation_currency").
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The income statement.</returns>
    [HttpGet("income-statement", Name = "general-ledger.reports.income-statement")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<IncomeStatementReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> IncomeStatement(CancellationToken cancellationToken)
    {
        var report = await mediator.Send(LedgerReportRequest.ReadIncomeStatement(Request.Query), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(report));
    }

    /// <summary>
    /// Reads the trial balance of a range of dates ("from", "to", comparison range, dimensions, "ledger", "columns" 2 or 4,
    /// "presentation_currency").
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The trial balance.</returns>
    [HttpGet("trial-balance", Name = "general-ledger.reports.trial-balance")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<TrialBalanceReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> TrialBalance(CancellationToken cancellationToken)
    {
        var report = await mediator.Send(LedgerReportRequest.ReadTrialBalance(Request.Query), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(report));
    }
}
