// <copyright file="BillingIntervals.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.SubscriptionBilling;

/// <summary>
/// The billing intervals of a subscription plan and the months each one covers.
/// </summary>
public static class BillingIntervals
{
    /// <summary>Every month.</summary>
    public const string Monthly = "monthly";

    /// <summary>Every three months.</summary>
    public const string Quarterly = "quarterly";

    /// <summary>Every six months.</summary>
    public const string Semiannual = "semiannual";

    /// <summary>Every twelve months.</summary>
    public const string Annual = "annual";

    /// <summary>Gets the intervals a plan accepts.</summary>
    public static IReadOnlyList<string> All { get; } = [Monthly, Quarterly, Semiannual, Annual];

    /// <summary>Gets the months of one interval (the legacy "yearly" and "multi_year" values are read too).</summary>
    /// <param name="interval">The interval.</param>
    /// <returns>The months, or 0 when the interval is unknown.</returns>
    public static int MonthsOf(string interval) => interval switch
    {
        Monthly => 1,
        Quarterly => 3,
        Semiannual => 6,
        Annual or "yearly" => 12,
        "multi_year" => 24,
        _ => 0,
    };
}
