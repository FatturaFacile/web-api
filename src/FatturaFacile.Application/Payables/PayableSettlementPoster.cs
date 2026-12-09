// <copyright file="PayableSettlementPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Purchases.SupplierInvoices;
using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Records on the received supplier documents what a payment run settles (Laravel "RecordSupplierPayment" as called by
/// "PaymentRunService::payInvoice"): the cash transfer, the cash discount and the credit notes offset. As in Laravel, each payment
/// books its own ledger entry through <see cref="ISupplierPaymentJournalPoster"/>.
/// </summary>
/// <param name="payments">The payments of the received documents.</param>
/// <param name="invoices">The received documents.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="journal">The ledger entry of a supplier payment.</param>
public sealed class PayableSettlementPoster(
    IRepository<SupplierPayment> payments,
    IRepository<PassiveInvoice> invoices,
    ITenantProvider tenants,
    ISupplierPaymentJournalPoster journal)
{
    private const string PaymentNotes = "Payment run";
    private const string DiscountNotes = "Cash discount (Skonto)";
    private const string OffsetNotes = "Credit note offset";

    private readonly Dictionary<Guid, decimal> _paid = [];

    /// <summary>
    /// Settles an invoice-backed item: cash, cash discount and the credit notes offset against it.
    /// </summary>
    /// <param name="item">The open item.</param>
    /// <param name="row">The row of the run.</param>
    /// <param name="offsets">The credit note offsets against the item.</param>
    /// <param name="itemsById">The items of the run, to find the credit notes.</param>
    /// <param name="run">The date, number and paying bank account of the run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The task of the settlement.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The supplier document of the item is missing.</exception>
    public Task PayInvoiceAsync(PayableOpenItem item, PayablePaymentRunItem row, IReadOnlyList<PayablePaymentRunOffset> offsets, IReadOnlyDictionary<Guid, PayableOpenItem> itemsById, PaymentRunStamp run, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(row);
        ArgumentNullException.ThrowIfNull(offsets);
        ArgumentNullException.ThrowIfNull(itemsById);
        ArgumentNullException.ThrowIfNull(run);
        return PayInvoiceCoreAsync(item, row, offsets, itemsById, run, cancellationToken);
    }

    private Task<PassiveInvoice?> LoadAsync(Guid? id, CancellationToken cancellationToken) =>
        id is { } invoiceId ? invoices.GetByIdAsync(invoiceId, cancellationToken) : Task.FromResult<PassiveInvoice?>(null);

    private async Task RecordAsync(PassiveInvoice invoice, decimal amount, string type, PaymentStamp stamp, CancellationToken cancellationToken)
    {
        var isCreditUse = string.Equals(type, SupplierPayment.CreditUsedType, StringComparison.Ordinal);
        if (invoice.IsCreditNote && !isCreditUse)
        {
            throw RequestValidationException.ForField(nameof(invoice), "Credit notes cannot be paid.");
        }

        if (invoice.IsPaymentBlocked)
        {
            throw RequestValidationException.ForField(nameof(invoice), $"Invoice {invoice.InvoiceNumber} is not approved for payment.");
        }

        var paid = await PaidAsync(invoice, cancellationToken).ConfigureAwait(false);
        var rounded = PayableMoney.Round(amount);
        if (rounded > PayableMoney.Round(invoice.AmountDue - paid))
        {
            throw RequestValidationException.ForField(nameof(amount), "The payment exceeds the balance of the supplier document.");
        }

        var payment = new SupplierPayment(invoice.Id, rounded, stamp.PaidAt, type);
        payment.AssignTenant(invoice.TenantId ?? tenants.TenantId);
        payment.SetDetails(invoice.Currency, stamp.Reference, stamp.Notes);
        payment.SetOffset(stamp.OffsetInvoiceId);
        await payments.AddAsync(payment, cancellationToken).ConfigureAwait(false);
        _paid[invoice.Id] = PayableMoney.Round(paid + rounded);
        invoice.ApplyPaid(_paid[invoice.Id]);
        _ = await journal.PostAsync(invoice, payment, bankLedgerAccountId: null, stamp.Iban, cancellationToken).ConfigureAwait(false);
    }

    private async Task<decimal> PaidAsync(PassiveInvoice invoice, CancellationToken cancellationToken)
    {
        if (_paid.TryGetValue(invoice.Id, out var known))
        {
            return known;
        }

        var stored = await payments.ListAsync(p => p.PassiveInvoiceId == invoice.Id, cancellationToken).ConfigureAwait(false);
        var total = PayableMoney.Round(stored.Where(p => !string.Equals(p.Type, SupplierPayment.BankFeeType, StringComparison.Ordinal)).Sum(p => p.Amount));
        _paid[invoice.Id] = total;
        return total;
    }

    private async Task PayInvoiceCoreAsync(PayableOpenItem item, PayablePaymentRunItem row, IReadOnlyList<PayablePaymentRunOffset> offsets, IReadOnlyDictionary<Guid, PayableOpenItem> itemsById, PaymentRunStamp run, CancellationToken cancellationToken)
    {
        var invoice = await LoadAsync(item.PassiveInvoiceId, cancellationToken).ConfigureAwait(false)
            ?? throw PayableErrors.ItemNotFound();
        if (row.CashAmount > 0m)
        {
            await RecordAsync(invoice, row.CashAmount, SupplierPayment.PaymentType, new PaymentStamp(run, PaymentNotes, OffsetInvoiceId: null), cancellationToken).ConfigureAwait(false);
        }

        if (row.SkontoAmount > 0m)
        {
            await RecordAsync(invoice, row.SkontoAmount, SupplierPayment.CashDiscountType, new PaymentStamp(run, DiscountNotes, OffsetInvoiceId: null), cancellationToken).ConfigureAwait(false);
        }

        foreach (var offset in offsets)
        {
            var credit = itemsById.GetValueOrDefault(offset.CreditItemId);
            var creditInvoice = await LoadAsync(credit?.PassiveInvoiceId, cancellationToken).ConfigureAwait(false);
            await RecordAsync(invoice, offset.Amount, SupplierPayment.CreditOffsetType, new PaymentStamp(run, OffsetNotes, creditInvoice?.Id), cancellationToken).ConfigureAwait(false);
            if (creditInvoice is not null)
            {
                await RecordAsync(creditInvoice, offset.Amount, SupplierPayment.CreditUsedType, new PaymentStamp(run, "Offset against " + invoice.InvoiceNumber, invoice.Id), cancellationToken).ConfigureAwait(false);
            }
        }
    }

    private sealed record PaymentStamp(PaymentRunStamp Run, string Notes, Guid? OffsetInvoiceId)
    {
        public DateOnly PaidAt => Run.PaidAt;

        public string Reference => Run.RunNumber;

        public string? Iban => Run.Iban;
    }
}
