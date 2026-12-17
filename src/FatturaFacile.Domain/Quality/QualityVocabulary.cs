// <copyright file="QualityVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Quality;

/// <summary>The coded values of the quality module.</summary>
public static class QualityVocabulary
{
    /// <summary>The "open" value.</summary>
    public const string Open = "open";

    /// <summary>The "investigating" value.</summary>
    public const string Investigating = "investigating";

    /// <summary>The "containment" value.</summary>
    public const string Containment = "containment";

    /// <summary>The "rca_in_progress" value.</summary>
    public const string RcaInProgress = "rca_in_progress";

    /// <summary>The "capa_in_progress" value.</summary>
    public const string CapaInProgress = "capa_in_progress";

    /// <summary>The "verification" value.</summary>
    public const string Verification = "verification";

    /// <summary>The "closed" value.</summary>
    public const string Closed = "closed";

    /// <summary>The "cancelled" value.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>The "in_progress" value.</summary>
    public const string InProgress = "in_progress";

    /// <summary>The "verified" value.</summary>
    public const string Verified = "verified";

    /// <summary>The "minor" value.</summary>
    public const string Minor = "minor";

    /// <summary>The "major" value.</summary>
    public const string Major = "major";

    /// <summary>The "critical" value.</summary>
    public const string Critical = "critical";

    /// <summary>The "medium" value.</summary>
    public const string Medium = "medium";

    /// <summary>The "corrective" value.</summary>
    public const string Corrective = "corrective";

    /// <summary>The "manufacturing" value.</summary>
    public const string Manufacturing = "manufacturing";

    /// <summary>Gets the sources.</summary>
    public static IReadOnlyList<string> Sources { get; } = ["supplier", "customer_complaint", "internal", "audit", Manufacturing];

    /// <summary>Gets the severities.</summary>
    public static IReadOnlyList<string> Severities { get; } = [Minor, Major, Critical];

    /// <summary>Gets the priorities.</summary>
    public static IReadOnlyList<string> Priorities { get; } = ["low", Medium, "high", "urgent"];

    /// <summary>Gets the containment types.</summary>
    public static IReadOnlyList<string> ContainmentTypes { get; } = ["quarantine", "rework", "scrap", "sort", "return_to_vendor", "use_as_is"];

    /// <summary>Gets the statuses of a non-conformity that can still change.</summary>
    public static IReadOnlyList<string> OpenStatuses { get; } = [Open, Investigating, Containment, RcaInProgress, CapaInProgress, Verification];

    /// <summary>Gets the statuses of an action that is not implemented yet.</summary>
    public static IReadOnlyList<string> PendingActionStatuses { get; } = [Open, InProgress];

    /// <summary>Gets the statuses of an action that do not block the closure.</summary>
    public static IReadOnlyList<string> SettledActionStatuses { get; } = [Verified, Cancelled];

    /// <summary>Gets the statuses a manual move can reach.</summary>
    public static IReadOnlyList<string> TransitionTargets { get; } = [Investigating, Containment, RcaInProgress, CapaInProgress, Verification];

    /// <summary>Gets the manual workflow moves from a status; closing and cancelling have their own operations.</summary>
    /// <param name="from">The current status.</param>
    /// <returns>The reachable statuses.</returns>
    public static IReadOnlyList<string> TransitionsFrom(string from) => from switch
    {
        Open => [Investigating, Containment, RcaInProgress],
        Investigating => [Containment, RcaInProgress, CapaInProgress],
        Containment => [RcaInProgress, CapaInProgress],
        RcaInProgress => [Containment, CapaInProgress],
        CapaInProgress => [RcaInProgress, Verification],
        Verification => [CapaInProgress],
        _ => [],
    };
}
