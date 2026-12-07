// <copyright file="IYearStatementQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Statements;

/// <summary>
/// A financial statement or export of one fiscal year (Laravel "FinancialAnalysisController" and "LocalizationPackController@fec":
/// "fiscal_year_id").
/// </summary>
public interface IYearStatementQuery
{
    /// <summary>
    /// Gets the fiscal year.
    /// </summary>
    public Guid? FiscalYearId { get; }
}
