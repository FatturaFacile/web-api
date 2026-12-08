// <copyright file="SdiInvoiceStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sdi;

/// <summary>
/// The SDI status of a sales invoice.
/// </summary>
public static class SdiInvoiceStatuses
{
    /// <summary>Nothing generated or sent.</summary>
    public const string Draft = "draft";

    /// <summary>The file was generated.</summary>
    public const string Generated = "generated";

    /// <summary>The file is being sent or SDI has it.</summary>
    public const string Sending = "sending";

    /// <summary>The file was sent.</summary>
    public const string Sent = "sent";

    /// <summary>Delivered.</summary>
    public const string Delivered = "delivered";

    /// <summary>Accepted.</summary>
    public const string Accepted = "accepted";

    /// <summary>Rejected.</summary>
    public const string Rejected = "rejected";

    /// <summary>Not delivered.</summary>
    public const string NotDelivered = "not_delivered";

    /// <summary>The provider refused the transmission.</summary>
    public const string Failed = "failed";

    private static readonly string[] Locked = [Sending, Delivered, Accepted, NotDelivered];

    /// <summary>
    /// Gets the statuses the transmission list can be filtered by.
    /// </summary>
    public static IReadOnlyList<string> Filterable { get; } = [Draft, Sending, Sent, Delivered, Accepted, Rejected, NotDelivered, Failed];

    /// <summary>
    /// Tells whether the file already reached, or is reaching, SDI and can no longer be regenerated.
    /// </summary>
    /// <param name="status">The status.</param>
    /// <returns><see langword="true"/> when the file is locked.</returns>
    public static bool IsLocked(string? status) => status is not null && Locked.Contains(status, StringComparer.Ordinal);
}
