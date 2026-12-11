// <copyright file="SubscriptionItemInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.SubscriptionBilling.Subscriptions;

/// <summary>
/// A line added to a new subscription next to its plan line, as sent by the client.
/// </summary>
/// <param name="ItemType">The kind of line; an add-on when absent.</param>
/// <param name="Description">The description.</param>
/// <param name="Quantity">The quantity; 1 when absent.</param>
/// <param name="UnitPrice">The unit price; 0 when absent.</param>
/// <param name="DiscountPercentage">The discount in percent; 0 when absent.</param>
/// <param name="TaxRate">The VAT rate.</param>
/// <param name="MetricId">The usage metric; usage metrics are not ported yet, so only null is accepted.</param>
public sealed record SubscriptionItemInput(
    Optional<string?> ItemType,
    Optional<string?> Description,
    Optional<decimal?> Quantity,
    Optional<decimal?> UnitPrice,
    Optional<decimal?> DiscountPercentage,
    Optional<decimal?> TaxRate,
    Optional<Guid?> MetricId);
