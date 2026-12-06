// <copyright file="PurchaseOrderConfirmationLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// A line of a supplier order confirmation. Quantities and prices are four-decimal strings, the line total variance a
/// two-decimal string.
/// </summary>
/// <param name="PurchaseOrderLineId">The confirmed order line.</param>
/// <param name="OrderedQuantity">The quantity of the order line.</param>
/// <param name="ConfirmedQuantity">The quantity the supplier confirmed.</param>
/// <param name="OrderedUnitPrice">The unit price of the order line.</param>
/// <param name="ConfirmedUnitPrice">The unit price the supplier confirmed.</param>
/// <param name="RequestedDeliveryDate">The delivery day the order asked for.</param>
/// <param name="ConfirmedDeliveryDate">The delivery day the supplier confirmed.</param>
/// <param name="QuantityVariance">The quantity variance.</param>
/// <param name="QuantityVarianceBase">The quantity variance in base units.</param>
/// <param name="PriceVariance">The price variance.</param>
/// <param name="PriceVariancePercent">The price variance in percent.</param>
/// <param name="LineTotalVariance">The price variance times the quantity.</param>
/// <param name="DeliveryDelayDays">The days of delay against the requested day.</param>
/// <param name="VarianceReason">The reason the supplier gave.</param>
public sealed record PurchaseOrderConfirmationLineDto(
    Guid PurchaseOrderLineId,
    string OrderedQuantity,
    string ConfirmedQuantity,
    string OrderedUnitPrice,
    string ConfirmedUnitPrice,
    DateOnly? RequestedDeliveryDate,
    DateOnly? ConfirmedDeliveryDate,
    string QuantityVariance,
    string QuantityVarianceBase,
    string PriceVariance,
    string PriceVariancePercent,
    string LineTotalVariance,
    int DeliveryDelayDays,
    string? VarianceReason);
