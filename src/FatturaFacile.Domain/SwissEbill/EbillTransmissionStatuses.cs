// <copyright file="EbillTransmissionStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.SwissEbill;

/// <summary>
/// The lifecycle of one eBill transmission (Laravel "EbillTransmissionStatus"): the allowed moves are the single source
/// of truth of the state machine.
/// </summary>
public static class EbillTransmissionStatuses
{
    /// <summary>Not handed to the network yet.</summary>
    public const string Draft = "draft";

    /// <summary>Waiting to be handed to the gateway.</summary>
    public const string Queued = "queued";

    /// <summary>Accepted by the gateway.</summary>
    public const string Transmitted = "transmitted";

    /// <summary>Visible in the e-banking of the debtor.</summary>
    public const string DeliveredToEbanking = "delivered_to_ebanking";

    /// <summary>Approved by the debtor.</summary>
    public const string ApprovedByDebtor = "approved_by_debtor";

    /// <summary>Rejected by the debtor.</summary>
    public const string RejectedByDebtor = "rejected_by_debtor";

    /// <summary>Failed for a technical reason.</summary>
    public const string FailedTechnical = "failed_technical";

    /// <summary>Paid and reconciled.</summary>
    public const string PaidReconciled = "paid_reconciled";

    /// <summary>Recalled or cancelled.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } =
        [Draft, Queued, Transmitted, DeliveredToEbanking, ApprovedByDebtor, RejectedByDebtor, FailedTechnical, PaidReconciled, Cancelled];

    /// <summary>
    /// Determines whether a transmission may move from one status to another.
    /// </summary>
    /// <param name="from">The current status.</param>
    /// <param name="to">The next status.</param>
    /// <returns><see langword="true"/> when the move is allowed.</returns>
    public static bool CanTransition(string from, string to) => AllowedNext(from).Contains(to, StringComparer.Ordinal);

    /// <summary>
    /// Determines whether a transmission still counts as the live delivery of its invoice.
    /// </summary>
    /// <param name="status">The status.</param>
    /// <returns><see langword="false"/> for a rejected, failed or cancelled transmission.</returns>
    public static bool IsActive(string status) => status is not (RejectedByDebtor or FailedTechnical or Cancelled);

    /// <summary>
    /// Gets the position on the happy path, used to ignore gateway notifications that arrive out of order.
    /// </summary>
    /// <param name="status">The status.</param>
    /// <returns>The rank.</returns>
    public static int Rank(string status) => status switch
    {
        Draft => 0,
        Queued or FailedTechnical => 1,
        Transmitted => 2,
        DeliveredToEbanking => 3,
        ApprovedByDebtor => 4,
        _ => 5,
    };

    private static IReadOnlyList<string> AllowedNext(string from) => from switch
    {
        Draft => [Queued, FailedTechnical, Cancelled],
        Queued => [Transmitted, FailedTechnical, Cancelled],

        // A bank may report approval without a delivery receipt, and a technical rejection can follow the acceptance.
        Transmitted => [DeliveredToEbanking, ApprovedByDebtor, RejectedByDebtor, PaidReconciled, FailedTechnical, Cancelled],
        DeliveredToEbanking => [ApprovedByDebtor, RejectedByDebtor, PaidReconciled, Cancelled],
        ApprovedByDebtor => [RejectedByDebtor, PaidReconciled],
        FailedTechnical => [Queued, Cancelled],
        _ => [],
    };
}
