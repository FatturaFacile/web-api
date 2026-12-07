// <copyright file="AuditTrailEvents.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.AuditTrail;

/// <summary>
/// The events of a journal the audit trail lists.
/// </summary>
public static class AuditTrailEvents
{
    /// <summary>
    /// The journal was created.
    /// </summary>
    public const string Created = "created";

    /// <summary>
    /// The journal was sent to approval.
    /// </summary>
    public const string Submitted = "submitted";

    /// <summary>
    /// The journal was approved.
    /// </summary>
    public const string Approved = "approved";

    /// <summary>
    /// The journal was rejected.
    /// </summary>
    public const string Rejected = "rejected";

    /// <summary>
    /// The journal was posted.
    /// </summary>
    public const string Posted = "posted";

    /// <summary>
    /// The journal was reversed.
    /// </summary>
    public const string Reversed = "reversed";

    /// <summary>
    /// Gets the events in the order they happen in the life of a journal.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [Created, Submitted, Approved, Rejected, Posted, Reversed];
}
