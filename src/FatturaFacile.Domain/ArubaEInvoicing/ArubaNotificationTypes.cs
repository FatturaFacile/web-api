// <copyright file="ArubaNotificationTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ArubaEInvoicing;

/// <summary>The types of the notifications the SDI sends about an invoice.</summary>
public static class ArubaNotificationTypes
{
    /// <summary>The SDI rejected the invoice (notifica di scarto).</summary>
    public const string Rejection = "NS";

    /// <summary>The invoice was delivered to the receiver (ricevuta di consegna).</summary>
    public const string Delivery = "RC";

    /// <summary>The invoice could not be delivered (notifica di mancata consegna).</summary>
    public const string NotDelivered = "MC";

    /// <summary>The outcome of the public administration (notifica esito).</summary>
    public const string Outcome = "NE";

    /// <summary>The deadline for the outcome expired (decorrenza termini).</summary>
    public const string DeadlineExpired = "DT";

    /// <summary>The invoice could not be delivered to an address that cannot be reached (attestazione di avvenuta trasmissione).</summary>
    public const string Attestation = "AT";

    /// <summary>The metadata file of an invoice (file dei metadati).</summary>
    public const string Metadata = "MT";

    /// <summary>Gets every type.</summary>
    public static IReadOnlyList<string> All { get; } = [Rejection, Delivery, NotDelivered, Outcome, DeadlineExpired, Attestation, Metadata];

    /// <summary>Gets the types the simulator can produce: the metadata file is not an event of the life of an invoice.</summary>
    public static IReadOnlyList<string> Simulable { get; } = [Rejection, Delivery, NotDelivered, Outcome, DeadlineExpired, Attestation];

    /// <summary>Gets the state of an issued invoice that a notification leads to.</summary>
    /// <param name="type">The type of the notification.</param>
    /// <param name="outcomeCode">The outcome code of the notification, "EC01" or "EC02" for an outcome.</param>
    /// <returns>The state, or <see langword="null"/> when the notification does not change it.</returns>
    public static string? StatusFor(string type, string? outcomeCode) => type switch
    {
        Rejection => ArubaInvoiceStatuses.Rejected,
        Delivery => ArubaInvoiceStatuses.Delivered,
        NotDelivered => ArubaInvoiceStatuses.NotDelivered,
        Attestation => ArubaInvoiceStatuses.UndeliverableAddress,
        DeadlineExpired => ArubaInvoiceStatuses.DeadlineExpired,
        Outcome when string.Equals(outcomeCode, ArubaEsitoCodes.Accepted, StringComparison.Ordinal) => ArubaInvoiceStatuses.Accepted,
        Outcome when string.Equals(outcomeCode, ArubaEsitoCodes.Refused, StringComparison.Ordinal) => ArubaInvoiceStatuses.Refused,
        _ => null,
    };
}
