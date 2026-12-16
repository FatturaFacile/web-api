// <copyright file="BomOutputRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ManufacturingCosting.Common;
using FatturaFacile.Application.ManufacturingCosting.Structure;
using FatturaFacile.Domain.ManufacturingCosting;

namespace FatturaFacile.Application.ManufacturingCosting.Rollup;

/// <summary>
/// The outputs of a bill of materials for the joint cost allocation: they come from the allocation rules of the bill or, when there are none,
/// from its own co-products and by-products (the main product carries the remainder).
/// </summary>
public static class BomOutputRules
{
    /// <summary>Builds the outputs, the main product first; empty when the bill has no secondary output.</summary>
    /// <param name="mainItemId">The item the bill produces.</param>
    /// <param name="bom">The bill of materials.</param>
    /// <param name="rules">The active rules of the bill.</param>
    /// <returns>The outputs.</returns>
    public static IReadOnlyList<JointCostOutput> Outputs(Guid mainItemId, CostingBom bom, IReadOnlyList<CoProductAllocationRule> rules)
    {
        ArgumentNullException.ThrowIfNull(bom);
        ArgumentNullException.ThrowIfNull(rules);
        var main = rules.FirstOrDefault(IsMain);
        var outputs = rules.Where(r => !IsMain(r))
            .Select(r => new JointCostOutput(r.ProductItemId, r.ProductType, r.AllocationMethod, r.OutputRatioQty, r.UnitSalesPrice, r.FurtherProcessingCostUnit, r.SellingCostUnit, r.PhysicalBasisUnit, r.FixedPercentage))
            .ToList();
        if (outputs.Count == 0)
        {
            outputs = [.. bom.Outputs.Select(o => new JointCostOutput(o.ProductItemId, o.ProductType, CostingContract.FixedPercentage, o.OutputRatioQuantity, 0m, 0m, 0m, 0m, o.CostAllocationPercentage))];
        }

        if (outputs.Count == 0)
        {
            return outputs;
        }

        var method = main?.AllocationMethod ?? outputs.Find(o => string.Equals(o.ProductType, CostingContract.CoProduct, StringComparison.Ordinal)
            && !string.Equals(o.Method, CostingContract.FixedPercentage, StringComparison.Ordinal))?.Method ?? CostingContract.FixedPercentage;
        outputs.Insert(0, new JointCostOutput(mainItemId, CostingContract.MainProduct, method, 1m, main?.UnitSalesPrice ?? 0m, main?.FurtherProcessingCostUnit ?? 0m, main?.SellingCostUnit ?? 0m, main?.PhysicalBasisUnit ?? 0m, main?.FixedPercentage));
        return outputs;
    }

    private static bool IsMain(CoProductAllocationRule rule) => string.Equals(rule.ProductType, CostingContract.MainProduct, StringComparison.Ordinal);
}
