// <copyright file="QuoteStatus.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// The statuses of a quote ("quotes.status") and their state machine (Laravel "QuoteStatus").
/// </summary>
/// <remarks>
/// Internal approval is optional: a draft may be sent or accepted directly. A quote waiting for approval cannot be
/// sent, accepted or converted until it is approved. A quote still open (draft, pending approval, approved or sent) can
/// be revised: the revision is a new quote and the old one becomes superseded. Rejected, expired and superseded quotes
/// are final.
/// </remarks>
public static class QuoteStatus
{
    /// <summary>
    /// The quote is being prepared.
    /// </summary>
    public const string Draft = "draft";

    /// <summary>
    /// The quote waits for an internal approval.
    /// </summary>
    public const string PendingApproval = "pending_approval";

    /// <summary>
    /// The quote was approved internally.
    /// </summary>
    public const string Approved = "approved";

    /// <summary>
    /// The quote was sent to the customer.
    /// </summary>
    public const string Sent = "sent";

    /// <summary>
    /// The customer accepted the quote.
    /// </summary>
    public const string Accepted = "accepted";

    /// <summary>
    /// The quote was rejected.
    /// </summary>
    public const string Rejected = "rejected";

    /// <summary>
    /// The quote passed its validity date.
    /// </summary>
    public const string Expired = "expired";

    /// <summary>
    /// A newer revision replaced the quote.
    /// </summary>
    public const string Superseded = "superseded";

    /// <summary>
    /// The legacy status of a quote that was invoiced (it only locks the quote, it is not part of the machine).
    /// </summary>
    public const string Invoiced = "invoiced";

    /// <summary>
    /// Gets the state machine of the quote statuses.
    /// </summary>
    public static DocumentStatusMachine Machine { get; } = new(new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
    {
        [Draft] = [PendingApproval, Approved, Sent, Accepted, Rejected, Expired, Superseded],
        [PendingApproval] = [Approved, Rejected, Superseded],
        [Approved] = [Sent, Accepted, Rejected, Expired, Superseded],
        [Sent] = [Accepted, Rejected, Expired, Superseded],
        [Accepted] = [],
        [Rejected] = [],
        [Expired] = [],
        [Superseded] = [],
    });

    /// <summary>
    /// Gets the statuses a quote can be revised or expired from.
    /// </summary>
    public static IReadOnlyList<string> Open { get; } = [Draft, PendingApproval, Approved, Sent];

    /// <summary>
    /// Gets the statuses the expiry run moves to "expired".
    /// </summary>
    public static IReadOnlyList<string> Expirable { get; } = [Draft, Approved, Sent];

    /// <summary>
    /// Gets the statuses a user may give a quote by hand when saving it; the approval statuses only come from the
    /// approval flow.
    /// </summary>
    public static IReadOnlyList<string> Manual { get; } = [Draft, Sent, Accepted, Rejected, Expired];

    /// <summary>
    /// Determines whether a quote in a status can still be revised.
    /// </summary>
    /// <param name="status">The status.</param>
    /// <returns><see langword="true"/> when the status is open.</returns>
    public static bool IsOpen(string? status) => status is not null && Open.Contains(status, StringComparer.Ordinal);

    /// <summary>
    /// Determines whether a quote in a status is locked against edits and deletion (accepted or invoiced).
    /// </summary>
    /// <param name="status">The status.</param>
    /// <returns><see langword="true"/> when the quote cannot be updated or deleted.</returns>
    public static bool IsLocked(string? status) =>
        string.Equals(status, Accepted, StringComparison.Ordinal) || string.Equals(status, Invoiced, StringComparison.Ordinal);
}
