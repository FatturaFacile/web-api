// <copyright file="PlanFeatureMetricTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.SubscriptionBilling;

/// <summary>
/// The kinds of feature a plan lists.
/// </summary>
public static class PlanFeatureMetricTypes
{
    /// <summary>The feature is on or off.</summary>
    public const string Boolean = "boolean";

    /// <summary>The feature has an included quantity, the rest is billed.</summary>
    public const string MeteredQuota = "metered_quota";

    /// <summary>The feature is not limited.</summary>
    public const string Unlimited = "unlimited";

    /// <summary>Gets the accepted metric types.</summary>
    public static IReadOnlyList<string> All { get; } = [Boolean, MeteredQuota, Unlimited];
}
