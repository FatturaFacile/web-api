// <copyright file="GetPeriodBalanceSheetQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Reports;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Statements;

/// <summary>
/// Reads the balance sheet at the end of a fiscal period (Laravel "FinancialStatementController@balanceSheet").
/// </summary>
public sealed record GetPeriodBalanceSheetQuery : IQuery<BalanceSheetReportDto>, IPeriodStatementQuery
{
    /// <inheritdoc/>
    public Guid? FiscalPeriodId { get; init; }

    /// <inheritdoc/>
    public string? PresentationCurrency { get; init; }
}
