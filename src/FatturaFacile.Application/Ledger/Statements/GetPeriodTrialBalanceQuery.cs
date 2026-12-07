// <copyright file="GetPeriodTrialBalanceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Reports;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Statements;

/// <summary>
/// Reads the trial balance of a fiscal period (Laravel "FinancialStatementController@trialBalance").
/// </summary>
public sealed record GetPeriodTrialBalanceQuery : IQuery<TrialBalanceReportDto>, IPeriodStatementQuery
{
    /// <inheritdoc/>
    public Guid? FiscalPeriodId { get; init; }

    /// <inheritdoc/>
    public string? PresentationCurrency { get; init; }
}
