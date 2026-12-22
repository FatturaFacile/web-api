// <copyright file="SelfInvoiceStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Esterometro;

/// <summary>The lifecycle statuses of a self-invoice (Laravel "SelfInvoiceStatus").</summary>
public static class SelfInvoiceStatuses
{
    /// <summary>Saved, not validated yet.</summary>
    public const string Draft = "DRAFT";

    /// <summary>The XML was built and validated.</summary>
    public const string Validated = "VALIDATED";

    /// <summary>Handed to the transmission, the channel did not answer yet.</summary>
    public const string PendingSend = "PENDING_SEND";

    /// <summary>Accepted by the SDI channel.</summary>
    public const string SentToSdi = "SENT_TO_SDI";

    /// <summary>SDI delivered it (RC) or the delivery is attested.</summary>
    public const string DeliveredRc = "DELIVERED_RC";

    /// <summary>SDI discarded it (NS).</summary>
    public const string RejectedNs = "REJECTED_NS";

    /// <summary>The channel refused the file.</summary>
    public const string FailedTransmission = "FAILED_TRANSMISSION";

    /// <summary>Cancelled by the user.</summary>
    public const string Cancelled = "CANCELLED";

    /// <summary>Gets every status.</summary>
    public static IReadOnlyList<string> All { get; } = [Draft, Validated, PendingSend, SentToSdi, DeliveredRc, RejectedNs, FailedTransmission, Cancelled];
}
