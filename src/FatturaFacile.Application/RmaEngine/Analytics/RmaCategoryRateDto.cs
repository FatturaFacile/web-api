// <copyright file="RmaCategoryRateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.RmaEngine.Analytics;

/// <summary>
/// The return rates of one product category.
/// </summary>
/// <param name="CategoryId">The category; none for the products without a category.</param>
/// <param name="Name">The name.</param>
/// <param name="UnitsSold">The units sold.</param>
/// <param name="ReturnedUnits">The returned units.</param>
/// <param name="ReturnRatePercent">The return rate, in percent.</param>
/// <param name="DefectiveRatePercent">The rate of defective returns, in percent.</param>
/// <param name="TransitDamageRatePercent">The rate of returns damaged in transit, in percent.</param>
/// <param name="RemorseRatePercent">The rate of returns by customer remorse, in percent.</param>
/// <param name="RefundAmount">The net refunds.</param>
/// <param name="RestockingFeeRecovered">The restocking fees recovered.</param>
public sealed record RmaCategoryRateDto(
    Guid? CategoryId,
    string? Name,
    decimal UnitsSold,
    decimal ReturnedUnits,
    decimal ReturnRatePercent,
    decimal DefectiveRatePercent,
    decimal TransitDamageRatePercent,
    decimal RemorseRatePercent,
    decimal RefundAmount,
    decimal RestockingFeeRecovered)
{
    /// <summary>
    /// Builds the rates of a category.
    /// </summary>
    /// <param name="categoryId">The category.</param>
    /// <param name="name">The name.</param>
    /// <param name="metrics">The rates.</param>
    /// <returns>The rates of the category.</returns>
    public static RmaCategoryRateDto From(Guid? categoryId, string? name, RmaRateMetrics metrics)
    {
        ArgumentNullException.ThrowIfNull(metrics);
        return new RmaCategoryRateDto(categoryId, name, metrics.UnitsSold, metrics.ReturnedUnits, metrics.ReturnRatePercent, metrics.DefectiveRatePercent, metrics.TransitDamageRatePercent, metrics.RemorseRatePercent, metrics.RefundAmount, metrics.RestockingFeeRecovered);
    }
}
