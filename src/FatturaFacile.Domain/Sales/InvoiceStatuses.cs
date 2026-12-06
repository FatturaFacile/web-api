// <copyright file="InvoiceStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// The workflow statuses of a sales invoice ("invoices.status") and their state machine (Laravel "InvoiceStatus"), and
/// the payment statuses ("invoices.payment_status").
/// </summary>
public static class InvoiceStatuses
{
    /// <summary>
    /// The invoice is a draft (a proforma stays in this status for good).
    /// </summary>
    public const string Draft = "draft";

    /// <summary>
    /// The invoice was approved and waits to be issued.
    /// </summary>
    public const string Approved = "approved";

    /// <summary>
    /// The invoice was issued: it has its fiscal number and is final.
    /// </summary>
    public const string Posted = "posted";

    /// <summary>
    /// Nothing was collected yet.
    /// </summary>
    public const string Unpaid = "unpaid";

    /// <summary>
    /// Part of the amount due was collected.
    /// </summary>
    public const string PartiallyPaid = "partially_paid";

    /// <summary>
    /// The whole amount due was collected.
    /// </summary>
    public const string Paid = "paid";

    /// <summary>
    /// Gets the state machine of the invoice statuses.
    /// </summary>
    public static DocumentStatusMachine Machine { get; } = new(new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
    {
        [Draft] = [Approved, Posted],
        [Approved] = [Posted],
        [Posted] = [],
    });
}
