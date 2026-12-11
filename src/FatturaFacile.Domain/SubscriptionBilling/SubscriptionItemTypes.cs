// <copyright file="SubscriptionItemTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.SubscriptionBilling;

/// <summary>
/// The kinds of line of a subscription.
/// </summary>
public static class SubscriptionItemTypes
{
    /// <summary>The line of the plan itself.</summary>
    public const string Plan = "plan";

    /// <summary>An add-on.</summary>
    public const string Addon = "addon";

    /// <summary>A support retainer.</summary>
    public const string SupportRetainer = "support_retainer";

    /// <summary>A hardware lease.</summary>
    public const string HardwareLease = "hardware_lease";

    /// <summary>A recurring charge.</summary>
    public const string Charge = "charge";

    /// <summary>A usage meter, billed in arrears.</summary>
    public const string UsageMeter = "usage_meter";

    /// <summary>Gets the kinds a client can add to a subscription.</summary>
    public static IReadOnlyList<string> Lines { get; } = [Addon, SupportRetainer, HardwareLease, Charge, UsageMeter];
}
