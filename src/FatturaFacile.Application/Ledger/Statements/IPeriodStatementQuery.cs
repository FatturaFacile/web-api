// <copyright file="IPeriodStatementQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Statements;

/// <summary>
/// A financial statement of one fiscal period (Laravel "FinancialStatementController": "fiscal_period_id" and, where the statement can
/// be translated, "presentation_currency").
/// </summary>
public interface IPeriodStatementQuery
{
    /// <summary>
    /// Gets the fiscal period.
    /// </summary>
    public Guid? FiscalPeriodId { get; }

    /// <summary>
    /// Gets the currency the amounts are translated into.
    /// </summary>
    public string? PresentationCurrency { get; }
}
