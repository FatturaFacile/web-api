// <copyright file="StoredQuadrature.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The stored rounding quadrature with the exact amounts the later steps work on.</summary>
public sealed record StoredQuadrature
{
    /// <summary>Gets the decimals kept.</summary>
    public int Scale { get; init; }

    /// <summary>Gets the rounding lines.</summary>
    public required RoundingCodes Codes { get; init; }

    /// <summary>Gets the exact balance sheet leaves.</summary>
    public IReadOnlyDictionary<string, decimal> BalanceSheetExact { get; init; } = new Dictionary<string, decimal>(StringComparer.Ordinal);

    /// <summary>Gets the exact income statement leaves.</summary>
    public IReadOnlyDictionary<string, decimal> IncomeStatementExact { get; init; } = new Dictionary<string, decimal>(StringComparer.Ordinal);

    /// <summary>Gets the exact opening balance sheet leaves.</summary>
    public IReadOnlyDictionary<string, decimal> OpeningBalanceSheetExact { get; init; } = new Dictionary<string, decimal>(StringComparer.Ordinal);

    /// <summary>Gets the result of the year before.</summary>
    public decimal OpeningProfit { get; init; }

    /// <summary>Gets the income statement difference.</summary>
    public decimal IncomeStatementResidual { get; init; }

    /// <summary>Gets the balance sheet difference.</summary>
    public decimal BalanceSheetResidual { get; init; }

    /// <summary>Gets the rounding reserve.</summary>
    public decimal RoundingReserve { get; init; }

    /// <summary>Gets the rounding income.</summary>
    public decimal RoundingIncome { get; init; }

    /// <summary>Gets the rounding cost.</summary>
    public decimal RoundingCost { get; init; }
}
