// <copyright file="SupplierPaymentRecorder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Purchases.SupplierInvoices;

/// <summary>
/// Registers payments made to a supplier and keeps the paid total and the payment status of the received document in line
/// with them (Laravel "RecordSupplierPayment"). Only the amount imputed to the supply counts: a bank fee is a separate bank
/// cost of the company and never reduces the debt. The caller books the payment through "ISupplierPaymentJournalPoster".
/// </summary>
/// <param name="payments">The payment repository.</param>
/// <param name="tenants">The tenant provider.</param>
public sealed class SupplierPaymentRecorder(IRepository<SupplierPayment> payments, ITenantProvider tenants)
{
    private readonly List<SupplierPayment> _added = [];

    /// <summary>
    /// Refuses to pay a credit note, a document blocked by the approval workflow or by the three-way match.
    /// </summary>
    /// <param name="invoice">The document.</param>
    /// <exception cref="RequestValidationException">The document cannot be paid (error on "invoice").</exception>
    public static void AssertPayable(PassiveInvoice invoice)
    {
        AssertNotCreditNote(invoice);
        AssertNotBlocked(invoice);
    }

    /// <summary>
    /// Refuses to pay a credit note: its balance is only consumed when it is offset against an invoice.
    /// </summary>
    /// <param name="invoice">The document.</param>
    /// <exception cref="RequestValidationException">The document is a credit note (error on "invoice").</exception>
    public static void AssertNotCreditNote(PassiveInvoice invoice)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        if (invoice.IsCreditNote)
        {
            throw RequestValidationException.ForField(nameof(invoice), "Credit notes cannot be paid.");
        }
    }

    /// <summary>
    /// Refuses to pay a document blocked by the approval workflow or by the three-way match.
    /// </summary>
    /// <param name="invoice">The document.</param>
    /// <exception cref="RequestValidationException">The payment is blocked (error on "invoice").</exception>
    public static void AssertNotBlocked(PassiveInvoice invoice)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        if (invoice.IsPaymentBlocked)
        {
            throw RequestValidationException.ForField(nameof(invoice), $"Invoice {invoice.InvoiceNumber} is not approved for payment.");
        }
    }

    /// <summary>
    /// Records a payment against a received document; nothing is saved.
    /// </summary>
    /// <param name="invoice">The tracked document.</param>
    /// <param name="amount">The amount paid (greater than zero).</param>
    /// <param name="paidAt">The payment date.</param>
    /// <param name="type">The payment type (see <see cref="SupplierPayment"/>).</param>
    /// <param name="notes">The notes, or <see langword="null"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The payment, tracked for insertion.</returns>
    /// <exception cref="RequestValidationException">The document is a credit note or blocked for payment, or the amount
    /// exceeds the balance.</exception>
    public Task<SupplierPayment> RecordAsync(PassiveInvoice invoice, decimal amount, DateOnly paidAt, string type, string? notes, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        ArgumentNullException.ThrowIfNull(type);
        AssertPayable(invoice);
        return RecordCoreAsync(invoice, Math.Round(amount, 2, MidpointRounding.AwayFromZero), paidAt, type, notes, cancellationToken);
    }

    private async Task<SupplierPayment> RecordCoreAsync(PassiveInvoice invoice, decimal amount, DateOnly paidAt, string type, string? notes, CancellationToken cancellationToken)
    {
        var imputed = !string.Equals(type, SupplierPayment.BankFeeType, StringComparison.Ordinal);
        if (imputed && amount > invoice.OpenAmount)
        {
            throw RequestValidationException.ForField(nameof(amount), "The payment exceeds the balance of the supplier document.");
        }

        var payment = new SupplierPayment(invoice.Id, amount, paidAt, type);
        payment.AssignTenant(invoice.TenantId ?? tenants.TenantId);
        payment.SetDetails(invoice.Currency, reference: null, notes);
        await payments.AddAsync(payment, cancellationToken).ConfigureAwait(false);
        _added.Add(payment);

        // The stored list misses the payments of this request that are not saved yet.
        var stored = await payments.ListAsync(p => p.PassiveInvoiceId == invoice.Id, cancellationToken).ConfigureAwait(false);
        var paid = stored.Concat(_added.Where(p => p.PassiveInvoiceId == invoice.Id))
            .DistinctBy(static p => p.Id)
            .Where(p => !string.Equals(p.Type, SupplierPayment.BankFeeType, StringComparison.Ordinal))
            .Sum(p => p.Amount);
        invoice.ApplyPaid(Math.Round(paid, 2, MidpointRounding.AwayFromZero));
        return payment;
    }
}
