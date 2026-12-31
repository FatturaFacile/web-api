// <copyright file="GovActionStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Governance;

/// <summary>The states of a remediation action and the changes allowed between them.</summary>
public static class GovActionStatuses
{
    /// <summary>Raised.</summary>
    public const string Open = "open";

    /// <summary>Being carried out.</summary>
    public const string InProgress = "in_progress";

    /// <summary>Done, waiting for the verification.</summary>
    public const string Completed = "completed";

    /// <summary>Verified by somebody else.</summary>
    public const string Verified = "verified";

    /// <summary>Dropped.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Gets the statuses of an action that is still to be carried out.</summary>
    public static IReadOnlyList<string> StillOpen { get; } = [Open, InProgress];

    /// <summary>Gets the allowed status changes: from => targets.</summary>
    public static IReadOnlyDictionary<string, IReadOnlyList<string>> Transitions { get; } = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
    {
        [Open] = [InProgress, Completed, Cancelled],
        [InProgress] = [Completed, Cancelled],
        [Completed] = [Verified, InProgress],
        [Verified] = [],
        [Cancelled] = [],
    };
}
