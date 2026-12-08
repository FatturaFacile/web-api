// <copyright file="EbillParticipantStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.SwissEbill;

/// <summary>
/// The enrollment of a participant of the eBill directory.
/// </summary>
public static class EbillParticipantStatuses
{
    /// <summary>Not known.</summary>
    public const string Unknown = "unknown";

    /// <summary>Can receive eBills.</summary>
    public const string Enrolled = "enrolled";

    /// <summary>Not in the directory.</summary>
    public const string NotEnrolled = "not_enrolled";

    /// <summary>Has not accepted the issuer yet.</summary>
    public const string PendingOptIn = "pending_opt_in";

    /// <summary>Temporarily unable to receive.</summary>
    public const string Suspended = "suspended";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Unknown, Enrolled, NotEnrolled, PendingOptIn, Suspended];
}
