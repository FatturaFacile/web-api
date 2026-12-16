// <copyright file="WipValuationMath.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.IndustrialCosting.Allocation;
using FatturaFacile.Domain.IndustrialCosting;

namespace FatturaFacile.Application.IndustrialCosting.Wip;

/// <summary>The value of a line: unit costs are per completed unit, a line in process counts at its degree of completion.</summary>
public static class WipValuationMath
{
    /// <summary>Values an item.</summary>
    /// <param name="standard">The accounting standard.</param>
    /// <param name="line">The item.</param>
    /// <returns>The valuation line, without its period.</returns>
    public static WipInventoryValuation Value(string standard, WipLineInput line)
    {
        ArgumentNullException.ThrowIfNull(line);
        var quantity = line.Quantity.Value ?? 0m;
        var factor = (line.CompletionPercentage.Value ?? 100m) / 100m;
        var direct = line.DirectCostUnit.Value ?? 0m;
        var absorption = InventoryMethodology.Absorb(standard, line.FixedOverheadUnit.Value ?? 0m, 1m, line.CapacityUtilization.Value ?? 1m);
        var overhead = (line.VariableOverheadUnit.Value ?? 0m) + absorption.Absorbed;
        var structure = InventoryMethodology.Structure(standard, direct, overhead, absorption.SubActivity, line.AdminCommercialUnit.Value ?? 0m);
        var scale = quantity * factor;
        return new WipInventoryValuation
        {
            AccountingStandard = standard,
            WarehouseId = line.WarehouseId.Value,
            ProductId = line.ProductId.Value,
            ProductLabel = line.ProductLabel.Value,
            ItemType = line.ItemType.Value!,
            Quantity = quantity,
            CompletionPercentage = factor * 100m,
            DirectCostComponent = CostRounding.Amount(direct * scale),
            IndirectIndustrialOverheadComponent = CostRounding.Amount(structure.CapitalizedOverhead * scale),
            ExcludedSubActivityCost = CostRounding.Amount(structure.ExcludedSubActivity * scale),
            ExcludedAdminCommercialCost = CostRounding.Amount(structure.ExcludedAdminCommercial * scale),
            UnitValuation = CostRounding.Rate(structure.InventoryCost * factor),
            TotalValuation = CostRounding.Amount(structure.InventoryCost * scale),
        };
    }
}
