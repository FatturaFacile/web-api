// <copyright file="HubTransmissionStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.SwissEbill;

namespace FatturaFacile.Domain.PagoPaEbillHub;

/// <summary>The statuses of a transmission as the hub shows them, derived from the lifecycle of the eBill transmission.</summary>
public static class HubTransmissionStatuses
{
    /// <summary>The transmission waits to be handed to the network.</summary>
    public const string Queued = "queued";

    /// <summary>The network accepted the transmission.</summary>
    public const string Submitted = "submitted";

    /// <summary>The invoice reached the e-banking of the debtor.</summary>
    public const string DeliveredToEbanking = "delivered_to_ebanking";

    /// <summary>The debtor opened the invoice.</summary>
    public const string Viewed = "viewed";

    /// <summary>The debtor approved the payment.</summary>
    public const string ApprovedForPayment = "approved_for_payment";

    /// <summary>The invoice is paid.</summary>
    public const string Paid = "paid";

    /// <summary>The debtor rejected the invoice.</summary>
    public const string Rejected = "rejected";

    /// <summary>The invoice went through the fallback channel.</summary>
    public const string FallbackTriggered = "fallback_triggered";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } =
        [Queued, Submitted, DeliveredToEbanking, Viewed, ApprovedForPayment, Paid, Rejected, FallbackTriggered];

    /// <summary>Gets the status the hub shows for a transmission.</summary>
    /// <param name="transmission">The transmission.</param>
    /// <returns>The hub status.</returns>
    public static string Of(EbillTransmission transmission)
    {
        ArgumentNullException.ThrowIfNull(transmission);
        return transmission.FallbackExecutedAt is not null ? FallbackTriggered : OfLifecycle(transmission);
    }

    private static string OfLifecycle(EbillTransmission transmission) => transmission.Status switch
    {
        EbillTransmissionStatuses.PaidReconciled => Paid,
        EbillTransmissionStatuses.RejectedByDebtor => Rejected,
        EbillTransmissionStatuses.ApprovedByDebtor => ApprovedForPayment,
        EbillTransmissionStatuses.DeliveredToEbanking => OfDelivered(transmission),
        EbillTransmissionStatuses.Transmitted => Submitted,
        _ => Queued,
    };

    private static string OfDelivered(EbillTransmission transmission) =>
        transmission.ViewedAt is null ? DeliveredToEbanking : Viewed;
}
