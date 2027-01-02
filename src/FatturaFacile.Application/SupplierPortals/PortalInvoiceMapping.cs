// <copyright file="PortalInvoiceMapping.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>How a supplier sees its invoices.</summary>
public static class PortalInvoiceMapping
{
    /// <summary>The approval state as the supplier sees it.</summary>
    /// <param name="invoice">The invoice.</param>
    /// <returns>"received", "in_approval", "approved", "on_hold" or "rejected".</returns>
    public static string ProcessingStatus(PassiveInvoice invoice)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        return invoice.ApprovalStatus switch
        {
            PassiveInvoiceStatuses.ApprovalMatchBlocked => "on_hold",
            PassiveInvoiceStatuses.ApprovalRejected => "rejected",
            PassiveInvoiceStatuses.ApprovalApproved => "approved",
            PassiveInvoiceStatuses.ApprovalPending or PassiveInvoiceStatuses.ApprovalInApproval => "in_approval",
            _ => "received",
        };
    }

    /// <summary>An amount with two decimals.</summary>
    /// <param name="value">The amount.</param>
    /// <returns>The text.</returns>
    public static string Money(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);

    /// <summary>A quantity with four decimals.</summary>
    /// <param name="value">The quantity.</param>
    /// <returns>The text.</returns>
    public static string Quantity(decimal value) => value.ToString("0.0000", CultureInfo.InvariantCulture);

    /// <summary>The row of an invoice.</summary>
    /// <param name="invoice">The invoice.</param>
    /// <returns>The row.</returns>
    public static PortalInvoiceRowDto ToRow(PassiveInvoice invoice)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        return new(invoice.Id, invoice.InvoiceNumber, invoice.DocumentType, invoice.Date, invoice.DueDate, Money(invoice.TotalAmount), Money(invoice.TotalPaid), invoice.Currency, ProcessingStatus(invoice), invoice.PaymentStatus);
    }

    /// <summary>The way of an invoice from reception to payment.</summary>
    /// <param name="invoice">The invoice.</param>
    /// <param name="paidAt">The day of the last payment.</param>
    /// <returns>The steps.</returns>
    public static IReadOnlyList<PortalInvoiceStepDto> Timeline(PassiveInvoice invoice, DateOnly? paidAt)
    {
        var processing = ProcessingStatus(invoice);
        var received = string.Equals(processing, "received", StringComparison.Ordinal);
        var approved = string.Equals(processing, "approved", StringComparison.Ordinal) || (received && invoice.ApprovalDecidedAt is not null);
        var stopped = string.Equals(processing, "rejected", StringComparison.Ordinal) || string.Equals(processing, "on_hold", StringComparison.Ordinal);
        return
        [
            new("received", Reached: true, invoice.CreatedAt),
            new("under_approval", !received || approved, At: null),
            new(stopped ? processing : "approved_for_payment", approved || stopped, invoice.ApprovalDecidedAt),
            new("paid", string.Equals(invoice.PaymentStatus, PassiveInvoiceStatuses.Paid, StringComparison.Ordinal), paidAt?.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc)),
        ];
    }
}
