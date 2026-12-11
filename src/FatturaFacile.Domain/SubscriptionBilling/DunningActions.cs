// <copyright file="DunningActions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.SubscriptionBilling;

/// <summary>
/// The actions of a dunning case, one per escalation level.
/// </summary>
public static class DunningActions
{
    /// <summary>The case was opened.</summary>
    public const string Opened = "opened";

    /// <summary>Level 1: a payment reminder.</summary>
    public const string PaymentReminder = "payment_reminder";

    /// <summary>Level 2: a formal notice.</summary>
    public const string FormalNotice = "formal_notice";

    /// <summary>Level 3: the subscription is suspended.</summary>
    public const string SubscriptionSuspended = "subscription_suspended";

    /// <summary>Level 4: the subscription is cancelled for non-payment.</summary>
    public const string SubscriptionCancelled = "subscription_cancelled";

    /// <summary>Gets the action of an escalation level (1 to 4).</summary>
    /// <param name="level">The level.</param>
    /// <returns>The action.</returns>
    public static string OfLevel(int level) => level switch
    {
        1 => PaymentReminder,
        2 => FormalNotice,
        3 => SubscriptionSuspended,
        _ => SubscriptionCancelled,
    };
}
