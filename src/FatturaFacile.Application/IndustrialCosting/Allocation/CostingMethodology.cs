// <copyright file="CostingMethodology.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.IndustrialCosting;

namespace FatturaFacile.Application.IndustrialCosting.Allocation;

/// <summary>What a valuation standard imputes in the BAB.</summary>
public static class CostingMethodology
{
    /// <summary>
    /// Gets the calculatory costs: the Swiss BAB imputes replacement depreciation and interest on the invested capital, the Italian
    /// OIC 13 carries only the costs of the financial accounting.
    /// </summary>
    /// <param name="standard">The standard.</param>
    /// <param name="center">The center.</param>
    /// <returns>The costs.</returns>
    public static ImputedCosts Imputed(string standard, IndustrialCostCenter center)
    {
        ArgumentNullException.ThrowIfNull(center);
        return string.Equals(standard, AccountingStandards.SwissBabFer, StringComparison.Ordinal)
            ? new ImputedCosts(
                Math.Round(center.KalkulatorischeDepreciationDelta, 4, MidpointRounding.AwayFromZero),
                Math.Round(center.InvestedCapitalBase * center.KalkulatorischeInterestRate / 12m, 4, MidpointRounding.AwayFromZero))
            : new ImputedCosts(0m, 0m);
    }
}
