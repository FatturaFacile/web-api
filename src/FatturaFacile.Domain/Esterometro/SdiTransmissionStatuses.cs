// <copyright file="SdiTransmissionStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Esterometro;

/// <summary>The SDI transmission statuses of a self-invoice (Laravel "SdiTransmissionStatus").</summary>
public static class SdiTransmissionStatuses
{
    /// <summary>Not transmitted.</summary>
    public const string Draft = "DRAFT";

    /// <summary>About to be sent.</summary>
    public const string PendingSend = "PENDING_SEND";

    /// <summary>Accepted by the channel.</summary>
    public const string SentToSdi = "SENT_TO_SDI";

    /// <summary>Delivered (RC).</summary>
    public const string DeliveredRc = "DELIVERED_RC";

    /// <summary>Discarded (NS).</summary>
    public const string RejectedNs = "REJECTED_NS";

    /// <summary>Refused by the channel.</summary>
    public const string FailedTransmission = "FAILED_TRANSMISSION";

    /// <summary>Gets every status.</summary>
    public static IReadOnlyList<string> All { get; } = [Draft, PendingSend, SentToSdi, DeliveredRc, RejectedNs, FailedTransmission];
}
