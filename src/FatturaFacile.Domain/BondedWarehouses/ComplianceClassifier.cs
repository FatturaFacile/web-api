// <copyright file="ComplianceClassifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.BondedWarehouses;

/// <summary>
/// Thresholds of the AEO internal control.
/// </summary>
public static class ComplianceClassifier
{
    private const decimal CguWarningPercent = 80m;
    private const decimal CguCriticalPercent = 95m;

    /// <summary>A variance up to 1% of the customs book is minor; above, or with an empty book, it is reported.</summary>
    private const decimal MinorVariancePercent = 1m;

    /// <summary>Classifies the difference between the physical stock and the customs book.</summary>
    /// <param name="physical">The physical quantity.</param>
    /// <param name="ledger">The quantity of the customs book.</param>
    /// <returns>The discrepancy status.</returns>
    public static string Variance(decimal physical, decimal ledger)
    {
        var difference = Math.Abs(Math.Round(physical - ledger, 4, MidpointRounding.AwayFromZero));
        return difference switch
        {
            0m => BondedWarehouseVocabulary.DiscrepancyMatched,
            _ when ledger > 0m && difference / ledger * 100m <= MinorVariancePercent => BondedWarehouseVocabulary.DiscrepancyMinor,
            _ => BondedWarehouseVocabulary.DiscrepancyCritical,
        };
    }

    /// <summary>Classifies the utilization of the guarantee.</summary>
    /// <param name="utilizationPercent">The share in use.</param>
    /// <returns>The discrepancy status.</returns>
    public static string CguThreshold(decimal utilizationPercent) => utilizationPercent switch
    {
        >= CguCriticalPercent => BondedWarehouseVocabulary.DiscrepancyCritical,
        >= CguWarningPercent => BondedWarehouseVocabulary.DiscrepancyMinor,
        _ => BondedWarehouseVocabulary.DiscrepancyMatched,
    };
}
