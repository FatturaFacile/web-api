// <copyright file="ExpenseReportStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ExpenseManagement;

/// <summary>The statuses of an expense report and the moves allowed between them.</summary>
public static class ExpenseReportStatuses
{
    /// <summary>The employee prepares the report.</summary>
    public const string Draft = "draft";

    /// <summary>Waiting for the approver.</summary>
    public const string Submitted = "submitted";

    /// <summary>The approver is reviewing it.</summary>
    public const string UnderReview = "under_review";

    /// <summary>Approved for reimbursement.</summary>
    public const string Approved = "approved";

    /// <summary>Rejected, to be corrected.</summary>
    public const string Rejected = "rejected";

    /// <summary>Posted to the accounts.</summary>
    public const string Posted = "posted";

    /// <summary>The employee has been reimbursed.</summary>
    public const string Reimbursed = "reimbursed";

    /// <summary>Cancelled.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Draft, Submitted, UnderReview, Approved, Rejected, Posted, Reimbursed, Cancelled];

    /// <summary>Gets the statuses of a report that is still open for its employee.</summary>
    public static IReadOnlyList<string> Open { get; } = [Draft, Submitted, UnderReview, Rejected];

    /// <summary>Gets the statuses of a report approved and not yet paid.</summary>
    public static IReadOnlyList<string> Unpaid { get; } = [Approved, Posted];

    /// <summary>Gets the statuses a report may move to from a status.</summary>
    /// <param name="status">The current status.</param>
    /// <returns>The accepted next statuses.</returns>
    public static IReadOnlyList<string> Next(string status) => status switch
    {
        Draft => [Submitted, Cancelled],
        Submitted => [UnderReview, Approved, Rejected, Cancelled],
        UnderReview => [Approved, Rejected, Cancelled],
        Rejected => [Draft, Submitted, Cancelled],
        Approved => [Posted, Cancelled],
        Posted => [Reimbursed],
        _ => [],
    };

    /// <summary>Tells whether a report may move from a status to another.</summary>
    /// <param name="from">The current status.</param>
    /// <param name="to">The wanted status.</param>
    /// <returns>True when the move is allowed.</returns>
    public static bool CanMove(string from, string to) => Next(from).Contains(to, StringComparer.Ordinal);

    /// <summary>Tells whether the lines of a report in a status can be changed.</summary>
    /// <param name="status">The status.</param>
    /// <returns>True for a draft or rejected report.</returns>
    public static bool IsEditable(string status) =>
        string.Equals(status, Draft, StringComparison.Ordinal) || string.Equals(status, Rejected, StringComparison.Ordinal);
}
