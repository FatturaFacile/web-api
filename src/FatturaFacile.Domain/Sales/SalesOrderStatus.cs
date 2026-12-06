// <copyright file="SalesOrderStatus.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// The statuses of a sales order ("sales_orders.status") and their state machine (Laravel "SalesOrderStatus").
/// </summary>
/// <remarks>
/// The life cycle is draft, confirmed, approved, in production, in fulfillment, shipped and completed. Any open status
/// can be cancelled; a draft, confirmed or on-hold order can be rejected. An order on hold goes back to confirmed once
/// the hold is released. Completed, cancelled and rejected orders are final. Credit, stock, fulfillment and billing
/// progress live in their own columns of the order.
/// </remarks>
public static class SalesOrderStatus
{
    /// <summary>
    /// The order is being prepared.
    /// </summary>
    public const string Draft = "draft";

    /// <summary>
    /// The order was confirmed.
    /// </summary>
    public const string Confirmed = "confirmed";

    /// <summary>
    /// The order was approved internally.
    /// </summary>
    public const string Approved = "approved";

    /// <summary>
    /// The order is on hold (for example on credit hold).
    /// </summary>
    public const string OnHold = "on_hold";

    /// <summary>
    /// The goods of the order are being produced.
    /// </summary>
    public const string InProduction = "in_production";

    /// <summary>
    /// Part of the order was delivered.
    /// </summary>
    public const string InFulfillment = "in_fulfillment";

    /// <summary>
    /// Every line of the order was delivered.
    /// </summary>
    public const string Shipped = "shipped";

    /// <summary>
    /// The order is completed.
    /// </summary>
    public const string Completed = "completed";

    /// <summary>
    /// The order was cancelled.
    /// </summary>
    public const string Cancelled = "cancelled";

    /// <summary>
    /// The internal approval of the order was refused.
    /// </summary>
    public const string Rejected = "rejected";

    private static readonly string[] Progress = [InProduction, InFulfillment, Shipped, Completed];

    /// <summary>
    /// Gets the state machine of the order statuses.
    /// </summary>
    public static DocumentStatusMachine Machine { get; } = new(new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
    {
        [Draft] = [Confirmed, Approved, OnHold, .. Progress, Cancelled, Rejected],
        [Confirmed] = [Approved, OnHold, .. Progress, Cancelled, Rejected],
        [Approved] = [Confirmed, OnHold, .. Progress, Cancelled],
        [OnHold] = [Confirmed, Cancelled, Rejected],
        [InProduction] = [OnHold, InFulfillment, Shipped, Completed, Cancelled],
        [InFulfillment] = [OnHold, Shipped, Completed, Cancelled],
        [Shipped] = [Completed],
        [Completed] = [],
        [Cancelled] = [],
        [Rejected] = [],
    });

    /// <summary>
    /// Gets the statuses a user may give an order by hand when saving it.
    /// </summary>
    public static IReadOnlyList<string> Manual { get; } = [Draft, Confirmed, InProduction, Shipped, Completed, Cancelled];

    /// <summary>
    /// Gets the statuses of an order whose lines can no longer be replaced.
    /// </summary>
    public static IReadOnlyList<string> LinesLocked { get; } = [Shipped, Completed, Cancelled, Rejected];

    /// <summary>
    /// Determines whether the lines of an order in a status are locked.
    /// </summary>
    /// <param name="status">The status.</param>
    /// <returns><see langword="true"/> when the lines cannot be replaced.</returns>
    public static bool AreLinesLocked(string? status) => status is not null && LinesLocked.Contains(status, StringComparer.Ordinal);
}
