// <copyright file="EbillNotificationTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.SwissEbill;

/// <summary>
/// What a gateway notification reports, independent of the wire format of the provider.
/// </summary>
public static class EbillNotificationTypes
{
    /// <summary>Visible in the e-banking.</summary>
    public const string Delivered = "delivered";

    /// <summary>Approved by the debtor.</summary>
    public const string Approved = "approved";

    /// <summary>Rejected by the debtor.</summary>
    public const string Rejected = "rejected";

    /// <summary>Paid.</summary>
    public const string Settled = "settled";

    /// <summary>Failed for a technical reason.</summary>
    public const string Failed = "failed";

    /// <summary>Recalled.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>
    /// Gets the status a notification moves a transmission to.
    /// </summary>
    /// <param name="type">The type.</param>
    /// <returns>The status.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The type does not exist.</exception>
    public static string TargetStatus(string type) => type switch
    {
        Delivered => EbillTransmissionStatuses.DeliveredToEbanking,
        Approved => EbillTransmissionStatuses.ApprovedByDebtor,
        Rejected => EbillTransmissionStatuses.RejectedByDebtor,
        Settled => EbillTransmissionStatuses.PaidReconciled,
        Failed => EbillTransmissionStatuses.FailedTechnical,
        Cancelled => EbillTransmissionStatuses.Cancelled,
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, "The notification type does not exist."),
    };
}
