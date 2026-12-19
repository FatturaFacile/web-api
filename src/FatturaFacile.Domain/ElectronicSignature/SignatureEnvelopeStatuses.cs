// <copyright file="SignatureEnvelopeStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ElectronicSignature;

/// <summary>The statuses of a signature envelope.</summary>
public static class SignatureEnvelopeStatuses
{
    /// <summary>Prepared and not sent.</summary>
    public const string Draft = "draft";

    /// <summary>Sent, nobody has signed yet.</summary>
    public const string Pending = "pending";

    /// <summary>Some recipients have signed.</summary>
    public const string PartiallySigned = "partially_signed";

    /// <summary>Everyone has signed and the document is sealed.</summary>
    public const string Completed = "completed";

    /// <summary>A recipient declined to sign.</summary>
    public const string Declined = "declined";

    /// <summary>The envelope expired before it was signed.</summary>
    public const string Expired = "expired";

    /// <summary>Voided by the sender.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Draft, Pending, PartiallySigned, Completed, Declined, Expired, Cancelled];

    /// <summary>Tells whether the envelope is out for signature.</summary>
    /// <param name="status">The status.</param>
    /// <returns>True for a pending or partially signed envelope.</returns>
    public static bool IsOpen(string status) =>
        string.Equals(status, Pending, StringComparison.Ordinal) || string.Equals(status, PartiallySigned, StringComparison.Ordinal);

    /// <summary>Tells whether the envelope is over.</summary>
    /// <param name="status">The status.</param>
    /// <returns>True for a completed, declined, expired or cancelled envelope.</returns>
    public static bool IsFinal(string status) =>
        string.Equals(status, Completed, StringComparison.Ordinal) || string.Equals(status, Declined, StringComparison.Ordinal)
        || string.Equals(status, Expired, StringComparison.Ordinal) || string.Equals(status, Cancelled, StringComparison.Ordinal);
}
