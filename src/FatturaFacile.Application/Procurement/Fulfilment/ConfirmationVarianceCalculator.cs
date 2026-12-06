// <copyright file="ConfirmationVarianceCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Compares a confirmed order line with the order line (Laravel "SupplierConfirmationService::record"): the variances in
/// quantity, price and delivery day, and the two verdicts they lead to (the line differs; a buyer must review it).
/// </summary>
public static class ConfirmationVarianceCalculator
{
    /// <summary>
    /// Computes the variances of a confirmed line.
    /// </summary>
    /// <param name="line">The order line.</param>
    /// <param name="confirmedQuantity">The confirmed quantity.</param>
    /// <param name="confirmedPrice">The confirmed unit price.</param>
    /// <param name="requested">The delivery day the order asked for, or <see langword="null"/>.</param>
    /// <param name="confirmed">The delivery day the supplier confirmed, or <see langword="null"/>.</param>
    /// <param name="reason">The reason the supplier gave, or <see langword="null"/>.</param>
    /// <returns>The variances.</returns>
    public static ConfirmationLineVariance Calculate(PurchaseOrderLine line, decimal confirmedQuantity, decimal confirmedPrice, DateOnly? requested, DateOnly? confirmed, string? reason)
    {
        ArgumentNullException.ThrowIfNull(line);
        var quantityVariance = ProcurementDecimal.Round(confirmedQuantity - line.QuantityOrdered, 4);
        var priceVariance = ProcurementDecimal.Round(confirmedPrice - line.UnitPrice, 4);
        var pricePercent = line.UnitPrice > 0m ? ProcurementDecimal.Round(priceVariance / line.UnitPrice * 100m, 4) : 0m;
        var delay = confirmed is { } due && requested is { } asked ? due.DayNumber - asked.DayNumber : 0;
        return new ConfirmationLineVariance(
            requested,
            confirmed,
            quantityVariance,
            PurchasePricing.ToBase(quantityVariance, line.UomConversionFactor),
            priceVariance,
            pricePercent,
            ProcurementDecimal.Round(priceVariance * confirmedQuantity),
            delay,
            reason);
    }

    /// <summary>
    /// Determines whether the line differs from the order: another quantity or price, or a later delivery.
    /// </summary>
    /// <param name="variance">The variances.</param>
    /// <returns><see langword="true"/> when the line differs.</returns>
    public static bool Differs(ConfirmationLineVariance variance)
    {
        ArgumentNullException.ThrowIfNull(variance);
        return variance.QuantityVariance != 0m || variance.PriceVariance != 0m || variance.DeliveryDelayDays > 0;
    }

    /// <summary>
    /// Determines whether a buyer must review the line: any quantity variance, or a price variance above the tolerance.
    /// </summary>
    /// <param name="variance">The variances.</param>
    /// <param name="tolerancePercent">The price tolerance of the supplier, in percent.</param>
    /// <returns><see langword="true"/> when the line needs a review.</returns>
    public static bool NeedsReview(ConfirmationLineVariance variance, decimal tolerancePercent)
    {
        ArgumentNullException.ThrowIfNull(variance);
        return variance.QuantityVariance != 0m || Math.Abs(variance.PriceVariancePercent) > ProcurementDecimal.Round(tolerancePercent, 4);
    }
}
