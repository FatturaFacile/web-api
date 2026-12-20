// <copyright file="ArubaInvoiceStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ArubaEInvoicing;

/// <summary>The states of an invoice transmitted through Aruba.</summary>
public static class ArubaInvoiceStatuses
{
    /// <summary>The invoice is being processed by Aruba.</summary>
    public const string Processing = "processing";

    /// <summary>Aruba could not process the invoice.</summary>
    public const string ProcessingError = "processing_error";

    /// <summary>The invoice was sent to the SDI.</summary>
    public const string Sent = "sent";

    /// <summary>The SDI rejected the invoice.</summary>
    public const string Rejected = "rejected";

    /// <summary>The SDI could not deliver the invoice.</summary>
    public const string NotDelivered = "not_delivered";

    /// <summary>The address of the receiver cannot be reached.</summary>
    public const string UndeliverableAddress = "undeliverable_address";

    /// <summary>The invoice was delivered to the receiver.</summary>
    public const string Delivered = "delivered";

    /// <summary>The public administration accepted the invoice.</summary>
    public const string Accepted = "accepted";

    /// <summary>The public administration refused the invoice.</summary>
    public const string Refused = "refused";

    /// <summary>The public administration did not answer within the deadline.</summary>
    public const string DeadlineExpired = "deadline_expired";

    /// <summary>The invoice was received from a supplier.</summary>
    public const string Received = "received";

    /// <summary>Gets every state.</summary>
    public static IReadOnlyList<string> All { get; } =
        [Processing, ProcessingError, Sent, Rejected, NotDelivered, UndeliverableAddress, Delivered, Accepted, Refused, DeadlineExpired, Received];

    /// <summary>Tells whether the state can not change any more.</summary>
    /// <param name="status">The state.</param>
    /// <returns><see langword="true"/> when no further notification is expected.</returns>
    public static bool IsFinal(string status) => status is not (Processing or Sent or Delivered);
}
