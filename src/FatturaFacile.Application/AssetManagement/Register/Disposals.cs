// <copyright file="Disposals.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AssetManagement;

namespace FatturaFacile.Application.AssetManagement.Register;

/// <summary>The cost and depreciation a ledger released through the disposals of an asset, seen from a year.</summary>
/// <param name="CostInYear">Cost disposed in the year.</param>
/// <param name="CostAfterYear">Cost disposed after the year.</param>
/// <param name="AccumulatedInYear">Depreciation released in the year.</param>
/// <param name="AccumulatedUpToYear">Depreciation released up to the end of the year.</param>
public sealed record Disposals(decimal CostInYear, decimal CostAfterYear, decimal AccumulatedInYear, decimal AccumulatedUpToYear)
{
    /// <summary>Sums the disposals of an asset. A disposal without the share of the ledger counts only for the statutory one.</summary>
    /// <param name="disposals">The completed disposals of the asset.</param>
    /// <param name="ledgerType">The ledger.</param>
    /// <param name="year">The year.</param>
    /// <returns>The sums.</returns>
    public static Disposals Of(IEnumerable<AssetDisposal> disposals, string ledgerType, int year)
    {
        ArgumentNullException.ThrowIfNull(disposals);
        ArgumentNullException.ThrowIfNull(ledgerType);
        var result = new Disposals(0m, 0m, 0m, 0m);
        foreach (var disposal in disposals)
        {
            var (cost, accumulated) = Share(disposal, ledgerType);
            var disposedIn = disposal.DisposalDate.Year;
            result = new Disposals(
                result.CostInYear + (disposedIn == year ? cost : 0m),
                result.CostAfterYear + (disposedIn > year ? cost : 0m),
                result.AccumulatedInYear + (disposedIn == year ? accumulated : 0m),
                result.AccumulatedUpToYear + (disposedIn <= year ? accumulated : 0m));
        }

        return result;
    }

    private static (decimal Cost, decimal Accumulated) Share(AssetDisposal disposal, string ledgerType)
    {
        var fallback = string.Equals(ledgerType, AssetLedgers.Statutory, StringComparison.Ordinal)
            ? (disposal.AssetCostAtDisposal, disposal.AccumulatedDepreciationAtDisposal)
            : (0m, 0m);
        return BookShareReader.Read(disposal.MetadataJson, ledgerType) ?? fallback;
    }
}
