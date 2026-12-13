// <copyright file="MandateStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CollectionRemittances;

/// <summary>The statuses of a mandate.</summary>
public static class MandateStatuses
{
    /// <summary>Just created.</summary>
    public const string Draft = "DRAFT";

    /// <summary>Signed document stored, not yet active.</summary>
    public const string PendingSignature = "PENDING_SIGNATURE";

    /// <summary>In use.</summary>
    public const string Active = "ACTIVE";

    /// <summary>Temporarily not collected.</summary>
    public const string Suspended = "SUSPENDED";

    /// <summary>Revoked.</summary>
    public const string Revoked = "REVOKED";

    /// <summary>Expired.</summary>
    public const string Expired = "EXPIRED";

    /// <summary>Gets every status.</summary>
    public static IReadOnlyList<string> All { get; } = [Draft, PendingSignature, Active, Suspended, Revoked, Expired];

    /// <summary>Tells whether a mandate can still be changed or activated.</summary>
    /// <param name="status">The status.</param>
    /// <returns>Whether it is draft, waiting or suspended.</returns>
    public static bool IsEditable(string status) => string.Equals(status, Draft, StringComparison.Ordinal) || string.Equals(status, PendingSignature, StringComparison.Ordinal) || string.Equals(status, Suspended, StringComparison.Ordinal);

    /// <summary>Tells whether a mandate is over.</summary>
    /// <param name="status">The status.</param>
    /// <returns>Whether it is revoked or expired.</returns>
    public static bool IsClosed(string status) => string.Equals(status, Revoked, StringComparison.Ordinal) || string.Equals(status, Expired, StringComparison.Ordinal);
}
