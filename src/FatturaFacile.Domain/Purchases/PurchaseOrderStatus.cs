// <copyright file="PurchaseOrderStatus.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Domain.Purchases;

/// <summary>
/// The statuses of a purchase order ("purchase_orders.status") and their state machine (Laravel "PurchaseOrderStatus"),
/// shared with the procurement module that writes the same table.
/// </summary>
/// <remarks>
/// draft, pending approval, approved, sent, confirmed (supplier order confirmation), partially received, received and
/// closed; a rejected order goes back to draft; any status before a receipt can be cancelled. A closed order reopens to
/// approved or to partially received. Cancelled orders are final.
/// </remarks>
public static class PurchaseOrderStatus
{
    /// <summary>
    /// The order is being prepared.
    /// </summary>
    public const string Draft = "draft";

    /// <summary>
    /// The order waits for an internal approval.
    /// </summary>
    public const string PendingApproval = "pending_approval";

    /// <summary>
    /// The order was approved internally.
    /// </summary>
    public const string Approved = "approved";

    /// <summary>
    /// The internal approval was refused.
    /// </summary>
    public const string Rejected = "rejected";

    /// <summary>
    /// The order was sent to the supplier.
    /// </summary>
    public const string Sent = "sent";

    /// <summary>
    /// The supplier confirmed the order.
    /// </summary>
    public const string Confirmed = "confirmed";

    /// <summary>
    /// Part of the goods was received.
    /// </summary>
    public const string PartiallyReceived = "partially_received";

    /// <summary>
    /// Every line was received.
    /// </summary>
    public const string Received = "received";

    /// <summary>
    /// The order is closed.
    /// </summary>
    public const string Closed = "closed";

    /// <summary>
    /// The order was cancelled.
    /// </summary>
    public const string Cancelled = "cancelled";

    /// <summary>
    /// Gets the state machine of the purchase order statuses.
    /// </summary>
    public static DocumentStatusMachine Machine { get; } = new(new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
    {
        [Draft] = [PendingApproval, Approved, Sent, Cancelled],
        [PendingApproval] = [Approved, Rejected, Draft, Cancelled],
        [Rejected] = [Draft, Cancelled],
        [Approved] = [Sent, Confirmed, PartiallyReceived, Received, Closed, Cancelled],
        [Sent] = [Confirmed, PartiallyReceived, Received, Closed, Cancelled],
        [Confirmed] = [PartiallyReceived, Received, Closed, Cancelled],
        [PartiallyReceived] = [Received, Closed],
        [Received] = [PartiallyReceived, Closed],
        [Closed] = [Approved, PartiallyReceived],
        [Cancelled] = [],
    });

    /// <summary>
    /// Gets the statuses in which the header and the lines of an order can be edited.
    /// </summary>
    public static IReadOnlyList<string> Editable { get; } = [Draft, Sent];

    /// <summary>
    /// Gets the statuses from which an order can be confirmed (sent to the supplier).
    /// </summary>
    public static IReadOnlyList<string> Confirmable { get; } = [Draft, Approved];

    /// <summary>
    /// Gets the statuses in which goods can be received against the order.
    /// </summary>
    public static IReadOnlyList<string> Receivable { get; } = [Approved, Sent, Confirmed, PartiallyReceived];

    /// <summary>
    /// Determines whether an order in a status can be edited.
    /// </summary>
    /// <param name="status">The status.</param>
    /// <returns><see langword="true"/> when the order can be edited.</returns>
    public static bool IsEditable(string? status) => status is not null && Editable.Contains(status, StringComparer.Ordinal);

    /// <summary>
    /// Determines whether an order in a status can be confirmed.
    /// </summary>
    /// <param name="status">The status.</param>
    /// <returns><see langword="true"/> when the order can be confirmed.</returns>
    public static bool IsConfirmable(string? status) => status is not null && Confirmable.Contains(status, StringComparer.Ordinal);

    /// <summary>
    /// Determines whether goods can be received against an order in a status.
    /// </summary>
    /// <param name="status">The status.</param>
    /// <returns><see langword="true"/> when goods can be received.</returns>
    public static bool IsReceivable(string? status) => status is not null && Receivable.Contains(status, StringComparer.Ordinal);
}
