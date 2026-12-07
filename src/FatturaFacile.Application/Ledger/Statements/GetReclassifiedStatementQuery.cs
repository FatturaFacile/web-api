// <copyright file="GetReclassifiedStatementQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Statements;

/// <summary>
/// Reads a fiscal year laid out by a statement scheme (Laravel "FinancialAnalysisController@reclassified").
/// </summary>
public sealed record GetReclassifiedStatementQuery : IQuery<ReclassifiedStatementDto>, IYearStatementQuery
{
    /// <summary>
    /// Gets the statement scheme.
    /// </summary>
    public Guid? SchemeId { get; init; }

    /// <inheritdoc/>
    public Guid? FiscalYearId { get; init; }
}
