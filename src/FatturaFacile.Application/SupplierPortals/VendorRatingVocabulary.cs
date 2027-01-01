// <copyright file="VendorRatingVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The codes of the vendor rating.</summary>
public static class VendorRatingVocabulary
{
    /// <summary>Delivery punctuality.</summary>
    public const string Delivery = "delivery";

    /// <summary>Incoming goods quality.</summary>
    public const string Quality = "quality";

    /// <summary>Price competitiveness.</summary>
    public const string Price = "price";

    /// <summary>Document compliance.</summary>
    public const string Compliance = "compliance";

    /// <summary>Tier A.</summary>
    public const string TierA = "A";

    /// <summary>Tier B.</summary>
    public const string TierB = "B";

    /// <summary>Tier C.</summary>
    public const string TierC = "C";

    /// <summary>Score below the minimum or a blocking compliance issue.</summary>
    public const string Blocked = "BLOCKED";

    /// <summary>The dashboard filter for suppliers without a tier.</summary>
    public const string Unrated = "UNRATED";

    /// <summary>Computed after an event.</summary>
    public const string EventTrigger = "EVENT";

    /// <summary>Computed by the daily run.</summary>
    public const string ScheduledTrigger = "SCHEDULED";

    /// <summary>Computed on request.</summary>
    public const string ManualTrigger = "MANUAL";

    /// <summary>Gets the KPIs in the order of the screens.</summary>
    public static IReadOnlyList<string> Kpis { get; } = [Delivery, Quality, Price, Compliance];

    /// <summary>Gets the triggers.</summary>
    public static IReadOnlyList<string> Triggers { get; } = [EventTrigger, ScheduledTrigger, ManualTrigger];

    /// <summary>Gets the tier filters of the dashboard.</summary>
    public static IReadOnlyList<string> TierFilters { get; } = [TierA, TierB, TierC, Blocked, Unrated];

    /// <summary>Gets the sort fields of the dashboard.</summary>
    public static IReadOnlyList<string> SortFields { get; } = ["score", "name", "tier", "delta", "computed_at"];
}
