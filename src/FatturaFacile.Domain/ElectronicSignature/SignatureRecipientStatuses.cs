// <copyright file="SignatureRecipientStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ElectronicSignature;

/// <summary>The statuses of a recipient of a signature envelope.</summary>
public static class SignatureRecipientStatuses
{
    /// <summary>Waiting for the turn to sign.</summary>
    public const string Waiting = "waiting";

    /// <summary>Has the link and may sign.</summary>
    public const string Pending = "pending";

    /// <summary>Opened the document.</summary>
    public const string Viewed = "viewed";

    /// <summary>The signature is pending at the provider.</summary>
    public const string Signing = "signing";

    /// <summary>Signed.</summary>
    public const string HasSigned = "signed";

    /// <summary>Declined to sign.</summary>
    public const string Declined = "declined";

    /// <summary>The envelope ended before the recipient signed.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Waiting, Pending, Viewed, Signing, HasSigned, Declined, Cancelled];

    /// <summary>Tells whether a recipient in the status may sign or decline.</summary>
    /// <param name="status">The status.</param>
    /// <returns>True for a pending, viewed or signing recipient.</returns>
    public static bool CanAct(string status) =>
        string.Equals(status, Pending, StringComparison.Ordinal) || string.Equals(status, Viewed, StringComparison.Ordinal) || string.Equals(status, Signing, StringComparison.Ordinal);
}
