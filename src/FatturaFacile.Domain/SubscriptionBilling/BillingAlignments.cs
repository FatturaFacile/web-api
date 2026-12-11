// <copyright file="BillingAlignments.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.SubscriptionBilling;

/// <summary>
/// How the billing periods of a subscription are aligned.
/// </summary>
public static class BillingAlignments
{
    /// <summary>The periods start on the day the billing started.</summary>
    public const string Anniversary = "anniversary";

    /// <summary>The periods start on the first day of a calendar month, quarter, half or year.</summary>
    public const string Calendar = "calendar";

    /// <summary>Gets the alignments a plan or a subscription accepts.</summary>
    public static IReadOnlyList<string> All { get; } = [Anniversary, Calendar];
}
