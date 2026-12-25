// <copyright file="GroupLotCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.GroupConsolidation;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Computes the amounts of single lots, with the rules of phase 2.</summary>
public static class GroupLotCalculator
{
    private const decimal MaxMargin = 999.9999m;

    /// <summary>Fills the margin, the unrealized profit, the depreciation and the deferred tax of a lot.</summary>
    /// <param name="lot">The lot.</param>
    public static void Apply(InventoryProfitLot lot)
    {
        ArgumentNullException.ThrowIfNull(lot);
        var (gain, depreciation, net, marginPct) = GroupUnrealizedProfit.Amounts(lot);
        lot.SellerMarginPct = ClampMargin(marginPct);
        lot.UpiAmount = gain;
        lot.DepreciationAdjustment = depreciation;
        lot.DtaAmount = GroupMath.PercentOf(net, lot.BuyerTaxRatePct);
    }

    /// <summary>Keeps a margin within what can be stored.</summary>
    /// <param name="margin">The margin.</param>
    /// <returns>The bounded margin.</returns>
    public static decimal ClampMargin(decimal margin) => Math.Clamp(margin, -MaxMargin, MaxMargin);

    /// <summary>Sums the lots after the share of the parties, as phase 2 books them.</summary>
    /// <param name="lots">The lots.</param>
    /// <param name="nodes">The entities.</param>
    /// <returns>The group totals.</returns>
    public static LotTotalsDto Totals(IReadOnlyList<InventoryProfitLot> lots, IReadOnlyList<GroupNodeInfo> nodes)
    {
        ArgumentNullException.ThrowIfNull(lots);
        ArgumentNullException.ThrowIfNull(nodes);
        var byId = nodes.ToDictionary(n => n.Id);
        var stock = 0m;
        var assets = 0m;
        var depreciation = 0m;
        var tax = 0m;
        foreach (var lot in lots)
        {
            var factor = Factor(lot, byId);
            if (factor is null or 0m)
            {
                continue;
            }

            var (lotGain, lotDepreciation, net, _) = GroupUnrealizedProfit.Amounts(lot);
            var gain = GroupMath.Round(lotGain * factor.Value);
            if (string.Equals(lot.Kind, GroupUnrealizedProfit.Inventory, StringComparison.Ordinal))
            {
                stock += gain;
            }
            else
            {
                assets += gain;
                depreciation += Math.Max(0m, GroupMath.Round(lotDepreciation * factor.Value));
            }

            tax += Math.Max(0m, GroupMath.Round(GroupMath.PercentOf(net, lot.BuyerTaxRatePct) * factor.Value));
        }

        return new LotTotalsDto
        {
            Upi = GroupMath.Text(stock + assets),
            Dta = GroupMath.Text(tax),
            InventoryUpi = GroupMath.Text(stock),
            FixedAssetUpi = GroupMath.Text(assets),
            DepreciationAdjustment = GroupMath.Text(depreciation),
        };
    }

    /// <summary>The share of the two parties of a lot.</summary>
    /// <param name="lot">The lot.</param>
    /// <param name="nodes">The entities by identifier.</param>
    /// <returns>The share, or <see langword="null"/> when a party is not part of the perimeter.</returns>
    public static decimal? Factor(InventoryProfitLot lot, IReadOnlyDictionary<Guid, GroupNodeInfo> nodes)
    {
        ArgumentNullException.ThrowIfNull(lot);
        ArgumentNullException.ThrowIfNull(nodes);
        return nodes.TryGetValue(lot.SellerNodeId, out var seller) && nodes.TryGetValue(lot.BuyerNodeId, out var buyer)
            ? GroupUnrealizedProfit.PartyShare(seller) * GroupUnrealizedProfit.PartyShare(buyer)
            : null;
    }
}
