// <copyright file="FxAccountingStrategies.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Domain.FxHedging;

namespace FatturaFacile.Application.FxHedging.Accounting;

/// <summary>
/// Picks the accounting strategy of a jurisdiction, CH or IT (Laravel "ComplianceStrategyResolver"). Any other jurisdiction is refused: there is no
/// rule set for it.
/// </summary>
public sealed class FxAccountingStrategies
{
    private readonly FxItalyAccountingStrategy _italy = new();
    private readonly FxSwitzerlandAccountingStrategy _switzerland = new();

    /// <summary>Tells whether a jurisdiction has a rule set.</summary>
    /// <param name="jurisdiction">The jurisdiction.</param>
    /// <returns><see langword="true"/> for CH and IT.</returns>
    public static bool Supports(string jurisdiction)
    {
        ArgumentNullException.ThrowIfNull(jurisdiction);
        return FxHedgingDefaults.Jurisdictions.Contains(jurisdiction.Trim().ToUpperInvariant(), StringComparer.Ordinal);
    }

    /// <summary>Gets the strategy of a jurisdiction.</summary>
    /// <param name="jurisdiction">The jurisdiction.</param>
    /// <returns>The strategy.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.BusinessRuleViolationException">The jurisdiction has no rule set.</exception>
    public FxAccountingStrategy ForJurisdiction(string jurisdiction)
    {
        ArgumentNullException.ThrowIfNull(jurisdiction);
        return jurisdiction.Trim().ToUpperInvariant() switch
        {
            FxHedgingDefaults.Switzerland => _switzerland,
            FxHedgingDefaults.Italy => _italy,
            _ => throw FxHedgingErrors.UnsupportedJurisdiction(jurisdiction),
        };
    }
}
