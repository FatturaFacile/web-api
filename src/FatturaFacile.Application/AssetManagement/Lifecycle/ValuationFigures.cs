// <copyright file="ValuationFigures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;

namespace FatturaFacile.Application.AssetManagement.Lifecycle;

/// <summary>
/// The figures of a valuation on the current statutory values (Laravel "AssetLifecycleService::valuationFigures"): the carrying amount before
/// and after, the signed total adjustment, the signed part that goes to the revaluation reserve and the unsigned part that goes to profit or
/// loss. An impairment loss (carrying amount less recoverable amount) is charged first against the revaluation surplus of the asset; a
/// revaluation upwards first reverses the losses recognised earlier in profit or loss and the rest goes to the reserve; a revaluation
/// downwards first reduces the surplus of the asset and the rest is a loss.
/// </summary>
/// <param name="Before">The carrying amount before.</param>
/// <param name="After">The carrying amount after.</param>
/// <param name="Adjustment">The signed total adjustment.</param>
/// <param name="Reserve">The signed part that goes to the revaluation reserve.</param>
/// <param name="ProfitLoss">The part that goes to profit or loss.</param>
public sealed record ValuationFigures(decimal Before, decimal After, decimal Adjustment, decimal Reserve, decimal ProfitLoss)
{
    /// <summary>Computes the figures of a valuation of an asset.</summary>
    /// <param name="asset">The asset.</param>
    /// <param name="type">The valuation type: revaluation or impairment.</param>
    /// <param name="fairValue">The fair value.</param>
    /// <param name="recoverableAmount">The recoverable amount.</param>
    /// <returns>The figures.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">There is no loss to recognise or nothing to revalue.</exception>
    public static ValuationFigures Compute(ManagedAsset asset, string type, decimal fairValue, decimal recoverableAmount)
    {
        ArgumentNullException.ThrowIfNull(asset);
        ArgumentNullException.ThrowIfNull(type);
        var before = AssetFormat.Round2(asset.CarryingAmount);
        var surplus = asset.RevaluationSurplusTotal;
        if (string.Equals(type, "impairment", StringComparison.Ordinal))
        {
            var loss = AssetFormat.Round2(before - recoverableAmount);
            if (loss <= 0m)
            {
                throw AssetManagementErrors.NoImpairmentLoss();
            }

            var reservePart = AssetFormat.Round2(Math.Min(loss, surplus));
            return new ValuationFigures(before, AssetFormat.Round2(before - loss), -loss, -reservePart, AssetFormat.Round2(loss - reservePart));
        }

        var delta = AssetFormat.Round2(fairValue - before);
        if (delta == 0m)
        {
            throw AssetManagementErrors.NothingToRevalue();
        }

        if (delta > 0m)
        {
            var profitLoss = AssetFormat.Round2(Math.Min(delta, asset.ImpairmentLossTotal));
            return new ValuationFigures(before, AssetFormat.Round2(fairValue), delta, AssetFormat.Round2(delta - profitLoss), profitLoss);
        }

        var decrease = Math.Abs(delta);
        var fromReserve = AssetFormat.Round2(Math.Min(decrease, surplus));
        return new ValuationFigures(before, AssetFormat.Round2(fairValue), delta, -fromReserve, AssetFormat.Round2(decrease - fromReserve));
    }
}
