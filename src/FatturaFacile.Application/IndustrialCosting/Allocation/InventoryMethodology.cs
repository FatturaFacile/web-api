// <copyright file="InventoryMethodology.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.IndustrialCosting;

namespace FatturaFacile.Application.IndustrialCosting.Allocation;

/// <summary>
/// How a standard builds the inventory value: the Italian OIC 13 absorbs the fixed overhead at normal capacity and keeps the idle capacity
/// out, the Swiss CO / GAAP FER carries the full Herstellkosten.
/// </summary>
public static class InventoryMethodology
{
    /// <summary>Splits the fixed overhead into absorbed and idle capacity.</summary>
    /// <param name="standard">The standard.</param>
    /// <param name="fixedOverhead">The fixed overhead.</param>
    /// <param name="normalHours">The normal capacity.</param>
    /// <param name="actualHours">The actual activity.</param>
    /// <returns>The split.</returns>
    public static Absorption Absorb(string standard, decimal fixedOverhead, decimal normalHours, decimal actualHours)
    {
        if (!IsItalian(standard) || normalHours <= 0m || actualHours >= normalHours)
        {
            return new Absorption(CostRounding.Amount(fixedOverhead), 0m);
        }

        var absorbed = CostRounding.Amount(fixedOverhead * Math.Max(0m, actualHours) / normalHours);
        return new Absorption(absorbed, CostRounding.Amount(fixedOverhead - absorbed));
    }

    /// <summary>Builds the cost tiers.</summary>
    /// <param name="standard">The standard.</param>
    /// <param name="directCost">The direct cost.</param>
    /// <param name="industrialOverhead">The industrial overhead.</param>
    /// <param name="subActivityCost">The idle capacity cost.</param>
    /// <param name="adminCommercialOverhead">The administrative and commercial overhead.</param>
    /// <returns>The tiers.</returns>
    public static CostStructure Structure(string standard, decimal directCost, decimal industrialOverhead, decimal subActivityCost, decimal adminCommercialOverhead)
    {
        var admin = CostRounding.Amount(adminCommercialOverhead);
        if (IsItalian(standard))
        {
            var inventory = CostRounding.Amount(directCost + industrialOverhead);
            var idle = CostRounding.Amount(subActivityCost);
            return new CostStructure(inventory, CostRounding.Amount(industrialOverhead), idle, admin, CostRounding.Amount(inventory + idle + admin));
        }

        var manufacturing = CostRounding.Amount(directCost + industrialOverhead + subActivityCost);
        return new CostStructure(
            manufacturing, CostRounding.Amount(industrialOverhead + subActivityCost), 0m, admin, CostRounding.Amount(manufacturing + adminCommercialOverhead));
    }

    private static bool IsItalian(string standard) => string.Equals(standard, AccountingStandards.ItalianOic13, StringComparison.Ordinal);
}
