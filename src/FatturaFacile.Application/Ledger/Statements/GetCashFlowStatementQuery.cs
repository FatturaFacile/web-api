// <copyright file="GetCashFlowStatementQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Statements;

/// <summary>
/// Reads the cash flow statement of a fiscal year (Laravel "FinancialAnalysisController@cashFlow").
/// </summary>
public sealed record GetCashFlowStatementQuery : IQuery<CashFlowDto>, IYearStatementQuery
{
    /// <inheritdoc/>
    public Guid? FiscalYearId { get; init; }
}
