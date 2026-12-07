// <copyright file="GetPeriodIncomeStatementQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Reports;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Statements;

/// <summary>
/// Reads the income statement of a fiscal period (Laravel "FinancialStatementController@incomeStatement").
/// </summary>
public sealed record GetPeriodIncomeStatementQuery : IQuery<IncomeStatementReportDto>, IPeriodStatementQuery
{
    /// <inheritdoc/>
    public Guid? FiscalPeriodId { get; init; }

    /// <inheritdoc/>
    public string? PresentationCurrency { get; init; }
}
