// <copyright file="CmmsWorkOrderVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Cmms;

/// <summary>The statuses, types and lifecycle of the CMMS work orders, and how they map onto the shared maintenance records.</summary>
public static class CmmsWorkOrderVocabulary
{
    /// <summary>Not yet released.</summary>
    public const string Draft = "draft";

    /// <summary>Released, not planned.</summary>
    public const string Open = "open";

    /// <summary>Planned.</summary>
    public const string Scheduled = "scheduled";

    /// <summary>Being worked on.</summary>
    public const string InProgress = "in_progress";

    /// <summary>Stopped until the spare parts arrive.</summary>
    public const string WaitingParts = "waiting_parts";

    /// <summary>Done.</summary>
    public const string Completed = "completed";

    /// <summary>Done and checked.</summary>
    public const string Closed = "closed";

    /// <summary>Dropped.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>The order of a plan.</summary>
    public const string Preventive = "preventive";

    /// <summary>The order of a condition.</summary>
    public const string Predictive = "predictive";

    /// <summary>The order of a failure.</summary>
    public const string Corrective = "corrective";

    /// <summary>Gets the statuses.</summary>
    public static IReadOnlyList<string> Statuses { get; } = [Draft, Open, Scheduled, InProgress, WaitingParts, Completed, Closed, Cancelled];

    /// <summary>Gets the types.</summary>
    public static IReadOnlyList<string> Types { get; } = [Preventive, Predictive, Corrective];

    /// <summary>Gets the statuses a work order can move to.</summary>
    /// <param name="status">The current status.</param>
    /// <returns>The next statuses.</returns>
    public static IReadOnlyList<string> Next(string status) => status switch
    {
        Draft => [Open, Cancelled],
        Open => [Scheduled, InProgress, Cancelled],
        Scheduled => [Open, InProgress, Cancelled],
        InProgress => [WaitingParts, Completed, Cancelled],
        WaitingParts => [InProgress, Cancelled],
        Completed => [Closed, InProgress],
        _ => [],
    };

    /// <summary>Tells whether the content of a work order can still change.</summary>
    /// <param name="status">The status.</param>
    /// <returns><see langword="false"/> once completed, closed or cancelled.</returns>
    public static bool IsEditable(string status) => status is not (Completed or Closed or Cancelled);

    /// <summary>Gets the CMMS status of a shared work order.</summary>
    /// <param name="orderStatus">The status of the shared order.</param>
    /// <param name="extendedStatus">The finer status of its quality data, if any.</param>
    /// <returns>The CMMS status.</returns>
    public static string Status(string orderStatus, string? extendedStatus) => orderStatus switch
    {
        "cancelled" => Cancelled,
        "completed" => string.Equals(extendedStatus, "verified", StringComparison.Ordinal) ? Closed : Completed,
        "in_progress" => string.Equals(extendedStatus, WaitingParts, StringComparison.Ordinal) ? WaitingParts : InProgress,
        _ => string.Equals(extendedStatus, Draft, StringComparison.Ordinal) || string.Equals(extendedStatus, Open, StringComparison.Ordinal) ? extendedStatus! : Scheduled,
    };

    /// <summary>Gets the CMMS type of a shared maintenance type.</summary>
    /// <param name="maintenanceType">The maintenance type.</param>
    /// <returns>The type.</returns>
    public static string Type(string maintenanceType) => maintenanceType switch
    {
        "predictive" or "condition_based" => Predictive,
        "corrective" or "emergency" => Corrective,
        _ => Preventive,
    };

    /// <summary>Gets the CMMS priority of a shared priority.</summary>
    /// <param name="orderPriority">The priority of the shared order.</param>
    /// <returns>The CMMS priority.</returns>
    public static string Priority(string orderPriority) => orderPriority switch
    {
        "medium" => CmmsPlanVocabulary.DefaultPriority,
        "critical" => "emergency",
        _ => orderPriority,
    };
}
