// <copyright file="StatementBundle.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The statements of a dossier with the exact amounts behind them.</summary>
public sealed record StatementBundle
{
    /// <summary>Gets the accounting standard.</summary>
    public required string Standard { get; init; }

    /// <summary>Gets the income statement method.</summary>
    public required string Method { get; init; }

    /// <summary>Gets the decimals kept.</summary>
    public required int Scale { get; init; }

    /// <summary>Gets the balance sheet catalogue.</summary>
    public required LineCatalog BalanceSheet { get; init; }

    /// <summary>Gets the income statement catalogue.</summary>
    public required LineCatalog IncomeStatement { get; init; }

    /// <summary>Gets the exact balance sheet leaves.</summary>
    public required IReadOnlyDictionary<string, decimal> BalanceSheetExact { get; init; }

    /// <summary>Gets the exact income statement leaves.</summary>
    public required IReadOnlyDictionary<string, decimal> IncomeStatementExact { get; init; }

    /// <summary>Gets the rounded statements.</summary>
    public required QuadratureResult Quadrature { get; init; }

    /// <summary>Gets the comparative balance sheet lines.</summary>
    public IReadOnlyDictionary<string, decimal>? ComparativeBalanceSheet { get; init; }

    /// <summary>Gets the comparative income statement lines.</summary>
    public IReadOnlyDictionary<string, decimal>? ComparativeIncomeStatement { get; init; }

    /// <summary>Gets the exact opening balance sheet leaves.</summary>
    public required IReadOnlyDictionary<string, decimal> OpeningBalanceSheet { get; init; }

    /// <summary>Gets the result of the year before.</summary>
    public required decimal OpeningProfit { get; init; }

    /// <summary>Gets the rounding lines.</summary>
    public required RoundingCodes Codes { get; init; }

    /// <summary>Gets the reclassification.</summary>
    public required ReclassificationReport Report { get; init; }
}
