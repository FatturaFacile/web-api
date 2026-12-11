// <copyright file="SubscriptionStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.SubscriptionBilling;

/// <summary>
/// The statuses of a subscription.
/// </summary>
public static class SubscriptionStatuses
{
    /// <summary>Not confirmed yet.</summary>
    public const string Draft = "draft";

    /// <summary>Waiting for an approval.</summary>
    public const string Pending = "pending";

    /// <summary>In its free trial.</summary>
    public const string Trialing = "trialing";

    /// <summary>Running and billed.</summary>
    public const string Active = "active";

    /// <summary>Running with an unpaid invoice.</summary>
    public const string PastDue = "past_due";

    /// <summary>Paused or suspended by hand.</summary>
    public const string Paused = "paused";

    /// <summary>Suspended by the dunning for an unpaid invoice.</summary>
    public const string Suspended = "suspended";

    /// <summary>Cancelled.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Ended with its term.</summary>
    public const string Expired = "expired";

    /// <summary>Gets the statuses a subscription is billed in.</summary>
    public static IReadOnlyList<string> Billable { get; } = [Trialing, Active, PastDue];

    /// <summary>Gets the statuses that end a subscription.</summary>
    public static IReadOnlyList<string> Closed { get; } = [Cancelled, Expired];
}
