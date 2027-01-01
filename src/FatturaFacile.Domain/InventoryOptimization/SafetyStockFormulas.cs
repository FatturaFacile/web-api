// <copyright file="SafetyStockFormulas.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.InventoryOptimization;

/// <summary>The safety stock formulas.</summary>
public static class SafetyStockFormulas
{
    /// <summary>Runs the uncertainty operation.</summary>
    /// <param name="leadTimeDays">The lead time days.</param>
    /// <param name="demandStdDev">The demand std dev.</param>
    /// <param name="seasonalDailyDemand">The seasonal daily demand.</param>
    /// <param name="leadTimeStdDev">The lead time std dev.</param>
    /// <returns>The result.</returns>
    public static double Uncertainty(double leadTimeDays, double demandStdDev, double seasonalDailyDemand, double leadTimeStdDev)
    {
        var variance = (Math.Max(0, leadTimeDays) * demandStdDev * demandStdDev) + (seasonalDailyDemand * seasonalDailyDemand * leadTimeStdDev * leadTimeStdDev);
        return Math.Sqrt(Math.Max(0, variance));
    }

    /// <summary>Runs the reorder point operation.</summary>
    /// <param name="seasonalDailyDemand">The seasonal daily demand.</param>
    /// <param name="leadTimeDays">The lead time days.</param>
    /// <param name="safetyStock">The safety stock.</param>
    /// <returns>The result.</returns>
    public static double ReorderPoint(double seasonalDailyDemand, double leadTimeDays, double safetyStock) =>
        (Math.Max(0, seasonalDailyDemand) * Math.Max(0, leadTimeDays)) + Math.Max(0, safetyStock);

    /// <summary>Runs the economic order quantity operation.</summary>
    /// <param name="annualDemand">The annual demand.</param>
    /// <param name="orderingCost">The ordering cost.</param>
    /// <param name="unitHoldingCost">The unit holding cost.</param>
    /// <param name="minimumOrderQuantity">The minimum order quantity.</param>
    /// <param name="packMultiple">The pack multiple.</param>
    /// <returns>The result.</returns>
    public static double EconomicOrderQuantity(double annualDemand, double orderingCost, double unitHoldingCost, double minimumOrderQuantity, double packMultiple)
    {
        if (unitHoldingCost <= 0 || annualDemand <= 0)
        {
            return 0;
        }

        var quantity = Math.Max(Math.Ceiling(Math.Sqrt(2 * annualDemand * Math.Max(0, orderingCost) / unitHoldingCost)), minimumOrderQuantity);
        return packMultiple > 0 ? Math.Ceiling(quantity / packMultiple) * packMultiple : quantity;
    }
}
