// <copyright file="PlanFeatureDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// A feature of a plan.
/// </summary>
/// <param name="FeatureCode">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="MetricType">The kind of feature.</param>
/// <param name="IncludedQuantity">The included quantity.</param>
/// <param name="OverageUnitPrice">The price of a unit above the included quantity.</param>
public sealed record PlanFeatureDto(string FeatureCode, string Name, string MetricType, decimal IncludedQuantity, decimal OverageUnitPrice);
