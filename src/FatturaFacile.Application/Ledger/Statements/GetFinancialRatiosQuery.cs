// <copyright file="GetFinancialRatiosQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Statements;

/// <summary>
/// Reads the financial ratios of a fiscal year (Laravel "FinancialAnalysisController@ratios").
/// </summary>
public sealed record GetFinancialRatiosQuery : IQuery<FinancialRatiosDto>, IYearStatementQuery
{
    /// <inheritdoc/>
    public Guid? FiscalYearId { get; init; }
}
