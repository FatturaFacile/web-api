// <copyright file="PrivacyRequestStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Privacy;

/// <summary>
/// The statuses of a data subject request.
/// </summary>
public static class PrivacyRequestStatuses
{
    /// <summary>
    /// The request is registered (initial status).
    /// </summary>
    public const string Received = "received";

    /// <summary>
    /// The identity of the requester is verified.
    /// </summary>
    public const string IdentityVerified = "identity_verified";

    /// <summary>
    /// The work on the request started.
    /// </summary>
    public const string InProgress = "in_progress";

    /// <summary>
    /// The request is fulfilled.
    /// </summary>
    public const string Completed = "completed";

    /// <summary>
    /// The request is rejected.
    /// </summary>
    public const string Rejected = "rejected";

    /// <summary>
    /// The erasure was done only in part because statutory retention applies.
    /// </summary>
    public const string PartiallyCompletedLegalHold = "partially_completed_legal_hold";

    /// <summary>
    /// Gets every status.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [Received, IdentityVerified, InProgress, Completed, Rejected, PartiallyCompletedLegalHold];

    /// <summary>
    /// Gets the statuses of a closed request.
    /// </summary>
    public static IReadOnlyList<string> Closed { get; } = [Completed, Rejected, PartiallyCompletedLegalHold];

    /// <summary>
    /// Determines whether a status closes the request.
    /// </summary>
    /// <param name="status">The status.</param>
    /// <returns><see langword="true"/> when the request is closed.</returns>
    public static bool IsClosed(string status) => Closed.Contains(status, StringComparer.Ordinal);
}
