// <copyright file="CpqQuoteStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Quoting;

/// <summary>
/// The lifecycle states of an interactive quote revision (Laravel "QuoteStatus").
/// </summary>
public static class CpqQuoteStatuses
{
    /// <summary>The revision is being edited.</summary>
    public const string Draft = "draft";

    /// <summary>The margin is below the guardrail: a manager must approve before the revision is sent.</summary>
    public const string PendingApproval = "pending_approval";

    /// <summary>The revision was sent to the customer.</summary>
    public const string Sent = "sent";

    /// <summary>The customer opened the proposal.</summary>
    public const string Viewed = "viewed";

    /// <summary>The customer asked for changes.</summary>
    public const string Negotiating = "negotiating";

    /// <summary>The customer signed.</summary>
    public const string Accepted = "accepted";

    /// <summary>The customer rejected the proposal.</summary>
    public const string Rejected = "rejected";

    /// <summary>The validity ended.</summary>
    public const string Expired = "expired";

    /// <summary>A newer revision replaced this one.</summary>
    public const string Superseded = "superseded";

    /// <summary>The accepted quote became an order or an invoice.</summary>
    public const string Converted = "converted";

    /// <summary>Gets every status.</summary>
    public static IReadOnlyList<string> All { get; } = [Draft, PendingApproval, Sent, Viewed, Negotiating, Accepted, Rejected, Expired, Superseded, Converted];

    /// <summary>
    /// Determines whether a status is known.
    /// </summary>
    /// <param name="status">The status.</param>
    /// <returns><see langword="true"/> when known.</returns>
    public static bool IsValid(string? status) => status is not null && All.Contains(status, StringComparer.Ordinal);

    /// <summary>
    /// Determines whether a revision in the status is frozen (immutable apart from its lifecycle columns).
    /// </summary>
    /// <param name="status">The status.</param>
    /// <returns><see langword="true"/> when frozen.</returns>
    public static bool IsFrozen(string status) =>
        !string.Equals(status, Draft, StringComparison.Ordinal) && !string.Equals(status, PendingApproval, StringComparison.Ordinal);

    /// <summary>
    /// Determines whether the customer can still act on a revision in the status.
    /// </summary>
    /// <param name="status">The status.</param>
    /// <returns><see langword="true"/> when open for the customer.</returns>
    public static bool IsOpenForCustomer(string status) =>
        string.Equals(status, Sent, StringComparison.Ordinal) || string.Equals(status, Viewed, StringComparison.Ordinal) || string.Equals(status, Negotiating, StringComparison.Ordinal);

    /// <summary>
    /// Determines whether a new revision can be cloned from a revision in the status.
    /// </summary>
    /// <param name="status">The status.</param>
    /// <returns><see langword="true"/> when a revision can be created.</returns>
    public static bool AllowsNewRevision(string status) =>
        IsOpenForCustomer(status) || string.Equals(status, Rejected, StringComparison.Ordinal) || string.Equals(status, Expired, StringComparison.Ordinal);
}
