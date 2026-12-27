// <copyright file="GovObligationStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Governance;

/// <summary>The states of an obligation and the changes allowed through the transition route.</summary>
public static class GovObligationStatuses
{
    /// <summary>Still to do.</summary>
    public const string Pending = "pending";

    /// <summary>Being worked on.</summary>
    public const string InProgress = "in_progress";

    /// <summary>Fulfilled, for a one-off obligation.</summary>
    public const string Completed = "completed";

    /// <summary>No longer due.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Gets the statuses of an obligation that is still to be fulfilled.</summary>
    public static IReadOnlyList<string> Open { get; } = [Pending, InProgress];

    /// <summary>Gets the allowed status changes: from => targets. Completion has its own action.</summary>
    public static IReadOnlyDictionary<string, IReadOnlyList<string>> Transitions { get; } = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
    {
        [Pending] = [InProgress, Cancelled],
        [InProgress] = [Pending, Cancelled],
        [Completed] = [],
        [Cancelled] = [Pending],
    };
}
