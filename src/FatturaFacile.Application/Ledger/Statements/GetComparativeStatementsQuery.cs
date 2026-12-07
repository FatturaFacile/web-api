// <copyright file="GetComparativeStatementsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Statements;

/// <summary>
/// Reads the comparative financial statements of a fiscal year (Laravel "FinancialAnalysisController@comparative").
/// </summary>
public sealed record GetComparativeStatementsQuery : IQuery<ComparativeStatementsDto>, IYearStatementQuery
{
    /// <inheritdoc/>
    public Guid? FiscalYearId { get; init; }
}
