// <copyright file="PlanFeatureInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.SubscriptionBilling.Plans;

/// <summary>
/// A feature of a plan as sent by the client.
/// </summary>
/// <param name="FeatureCode">The code, unique in the plan.</param>
/// <param name="Name">The name.</param>
/// <param name="MetricType">The kind of feature; a metered quota when absent.</param>
/// <param name="IncludedQuantity">The included quantity; 0 when absent.</param>
/// <param name="OverageUnitPrice">The price of a unit above the included quantity; 0 when absent.</param>
public sealed record PlanFeatureInput(
    Optional<string?> FeatureCode,
    Optional<string?> Name,
    Optional<string?> MetricType,
    Optional<decimal?> IncludedQuantity,
    Optional<decimal?> OverageUnitPrice);
