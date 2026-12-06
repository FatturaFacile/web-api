// <copyright file="ConfirmationLineVariance.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// The variances of a confirmed order line against the order line.
/// </summary>
/// <param name="RequestedDeliveryDate">The delivery day the order asked for, or <see langword="null"/>.</param>
/// <param name="ConfirmedDeliveryDate">The delivery day the supplier confirmed, or <see langword="null"/>.</param>
/// <param name="QuantityVariance">The confirmed less the ordered quantity.</param>
/// <param name="QuantityVarianceBase">The quantity variance in base units.</param>
/// <param name="PriceVariance">The confirmed less the ordered unit price.</param>
/// <param name="PriceVariancePercent">The price variance in percent of the ordered price.</param>
/// <param name="LineTotalVariance">The price variance times the confirmed quantity.</param>
/// <param name="DeliveryDelayDays">The days the confirmed day is after the requested day (negative when earlier).</param>
/// <param name="Reason">The reason the supplier gave for the variance, or <see langword="null"/>.</param>
public sealed record ConfirmationLineVariance(
    DateOnly? RequestedDeliveryDate,
    DateOnly? ConfirmedDeliveryDate,
    decimal QuantityVariance,
    decimal QuantityVarianceBase,
    decimal PriceVariance,
    decimal PriceVariancePercent,
    decimal LineTotalVariance,
    int DeliveryDelayDays,
    string? Reason);
