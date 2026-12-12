// <copyright file="RmaProductRateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.RmaEngine.Analytics;

/// <summary>
/// The return rates of one product.
/// </summary>
/// <param name="ProductId">The product.</param>
/// <param name="Sku">The SKU.</param>
/// <param name="Name">The name.</param>
/// <param name="UnitsSold">The units sold.</param>
/// <param name="ReturnedUnits">The returned units.</param>
/// <param name="ReturnRatePercent">The return rate, in percent.</param>
/// <param name="DefectiveRatePercent">The rate of defective returns, in percent.</param>
/// <param name="TransitDamageRatePercent">The rate of returns damaged in transit, in percent.</param>
/// <param name="RemorseRatePercent">The rate of returns by customer remorse, in percent.</param>
/// <param name="RefundAmount">The net refunds.</param>
/// <param name="RestockingFeeRecovered">The restocking fees recovered.</param>
public sealed record RmaProductRateDto(
    Guid ProductId,
    string? Sku,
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
    /// Builds the rates of a product.
    /// </summary>
    /// <param name="productId">The product.</param>
    /// <param name="sku">The SKU.</param>
    /// <param name="name">The name.</param>
    /// <param name="metrics">The rates.</param>
    /// <returns>The rates of the product.</returns>
    public static RmaProductRateDto From(Guid productId, string? sku, string? name, RmaRateMetrics metrics)
    {
        ArgumentNullException.ThrowIfNull(metrics);
        return new RmaProductRateDto(productId, sku, name, metrics.UnitsSold, metrics.ReturnedUnits, metrics.ReturnRatePercent, metrics.DefectiveRatePercent, metrics.TransitDamageRatePercent, metrics.RemorseRatePercent, metrics.RefundAmount, metrics.RestockingFeeRecovered);
    }
}
