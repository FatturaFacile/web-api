// <copyright file="ScorecardCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.ResponsibilityCenters;

namespace FatturaFacile.Application.ResponsibilityCenters;

/// <summary>Computes the profit and loss of a set of centers: a center with its descendants.</summary>
public static class ScorecardCalculator
{
    private static readonly string[] Direct = ["direct_material", "direct_labor"];

    private static readonly string[] Indirect = ["variable_overhead", "fixed_overhead", "opex"];

    /// <summary>Computes the figures.</summary>
    /// <param name="centerType">The type of the center the set belongs to.</param>
    /// <param name="scope">The center and its descendants.</param>
    /// <param name="postings">The ledger postings of the period.</param>
    /// <param name="transfers">The transfers of the period.</param>
    /// <returns>The figures.</returns>
    public static ScorecardDto Compute(
        string centerType,
        IReadOnlyCollection<ResponsibilityCenter> scope,
        IReadOnlyCollection<LedgerAmount> postings,
        IReadOnlyCollection<InternalTransfer> transfers)
    {
        ArgumentNullException.ThrowIfNull(scope);
        ArgumentNullException.ThrowIfNull(postings);
        ArgumentNullException.ThrowIfNull(transfers);
        var ids = scope.Select(c => c.Id).ToHashSet();
        var costCenters = scope.Select(c => c.AnalyticalCostCenterId).Where(id => id is not null).ToHashSet();
        var own = postings.Where(p => costCenters.Contains(p.CostCenterId)).ToList();
        var revenue = own.Where(p => string.Equals(p.NatureType, "revenue", StringComparison.Ordinal)).Sum(p => p.Amount);
        var direct = own.Where(p => Direct.Contains(p.NatureType, StringComparer.Ordinal)).Sum(p => p.Amount);
        var indirect = own.Where(p => Indirect.Contains(p.NatureType, StringComparer.Ordinal)).Sum(p => p.Amount);
        var supplied = transfers.Where(t => ids.Contains(t.FromCenterId)).Sum(t => t.Amount);
        var received = transfers.Where(t => ids.Contains(t.ToCenterId)).Sum(t => t.Amount);
        var margin = revenue + supplied - direct - received;
        var ebit = margin - indirect;
        var capital = scope.Sum(c => c.InvestedCapital);
        var holdsCapital = string.Equals(centerType, ResponsibilityCenterVocabulary.Profit, StringComparison.Ordinal)
            || string.Equals(centerType, ResponsibilityCenterVocabulary.Investment, StringComparison.Ordinal);
        decimal? returnPct = holdsCapital && capital > 0m ? Math.Round(ebit / capital * 100m, 2, MidpointRounding.AwayFromZero) : null;
        return new ScorecardDto(
            Format(revenue),
            Format(supplied),
            Format(direct),
            Format(indirect),
            Format(received),
            Format(margin),
            Format(ebit),
            Format(capital),
            returnPct,
            returnPct);
    }

    private static string Format(decimal amount) => amount.ToString("0.00", CultureInfo.InvariantCulture);
}
