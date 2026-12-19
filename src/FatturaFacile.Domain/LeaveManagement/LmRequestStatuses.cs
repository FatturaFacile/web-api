// <copyright file="LmRequestStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.LeaveManagement;

/// <summary>
/// The statuses of a leave request. "in_approval" is the intermediate status of an approval chain with at least one step
/// approved and one still waiting: the balance moves on the final approval, so it behaves like "pending_approval" everywhere.
/// </summary>
public static class LmRequestStatuses
{
    /// <summary>The request is a draft.</summary>
    public const string Draft = "draft";

    /// <summary>The request waits for a decision.</summary>
    public const string PendingApproval = "pending_approval";

    /// <summary>The request waits for the next step of its approval chain.</summary>
    public const string InApproval = "in_approval";

    /// <summary>The request is approved.</summary>
    public const string Approved = "approved";

    /// <summary>The request is rejected.</summary>
    public const string Rejected = "rejected";

    /// <summary>The request is cancelled.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Gets the statuses that wait for a decision.</summary>
    public static IReadOnlyList<string> Pending { get; } = [PendingApproval, InApproval];

    /// <summary>Gets the statuses that occupy the calendar: waiting for a decision, or approved.</summary>
    public static IReadOnlyList<string> Active { get; } = [PendingApproval, InApproval, Approved];

    /// <summary>Gets every status.</summary>
    public static IReadOnlyList<string> All { get; } = [Draft, PendingApproval, InApproval, Approved, Rejected, Cancelled];
}
