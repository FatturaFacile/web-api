// <copyright file="SubscriptionChangeTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.SubscriptionBilling;

/// <summary>
/// The kinds of change a subscription version records.
/// </summary>
public static class SubscriptionChangeTypes
{
    /// <summary>The creation of the subscription.</summary>
    public const string Initial = "initial";

    /// <summary>The activation of a subscription that waited for an approval.</summary>
    public const string Activation = "activation";

    /// <summary>A pause or a suspension.</summary>
    public const string Pause = "pause";

    /// <summary>The end of a pause.</summary>
    public const string Resume = "resume";

    /// <summary>The move to a dearer plan.</summary>
    public const string Upgrade = "upgrade";

    /// <summary>The move to a cheaper plan.</summary>
    public const string Downgrade = "downgrade";

    /// <summary>More seats.</summary>
    public const string QuantityIncrease = "quantity_increase";

    /// <summary>Fewer seats.</summary>
    public const string QuantityDecrease = "quantity_decrease";

    /// <summary>A cancellation that takes effect later.</summary>
    public const string CancellationScheduled = "cancellation_scheduled";

    /// <summary>The end of a cancelled subscription.</summary>
    public const string Cancellation = "cancellation";

    /// <summary>The end of a subscription that was not renewed.</summary>
    public const string Expiration = "expiration";

    /// <summary>The renewal of the term.</summary>
    public const string Renewal = "renewal";

    /// <summary>The end of the trial.</summary>
    public const string TrialConversion = "trial_conversion";

    /// <summary>The adjustment of the price with an inflation index.</summary>
    public const string Indexation = "indexation";

    /// <summary>The suspension of a subscription by the dunning for an unpaid invoice.</summary>
    public const string DunningSuspension = "dunning_suspension";

    /// <summary>The end of the suspension or past due status because the overdue invoices are paid.</summary>
    public const string DunningResolved = "dunning_resolved";
}
