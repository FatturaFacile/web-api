// <copyright file="PayableSettlementPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Records on the received supplier documents what a payment run settles (Laravel "RecordSupplierPayment" as called by
/// "PaymentRunService::payInvoice"): the cash transfer, the cash discount and the credit notes offset. The ledger entry of the
/// payments is booked once per run by <see cref="PaymentRunJournalPoster"/>.
/// </summary>
/// <param name="payments">The payments of the received documents.</param>
/// <param name="invoices">The received documents.</param>
/// <param name="tenants">The tenant provider.</param>
public sealed class PayableSettlementPoster(IRepository<SupplierPayment> payments, IRepository<PassiveInvoice> invoices, ITenantProvider tenants)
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
    /// <param name="paidAt">The execution date.</param>
    /// <param name="runNumber">The number of the run, used as payment reference.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The supplier document that was settled.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The supplier document of the item is missing.</exception>
    public Task<PassiveInvoice> PayInvoiceAsync(PayableOpenItem item, PayablePaymentRunItem row, IReadOnlyList<PayablePaymentRunOffset> offsets, IReadOnlyDictionary<Guid, PayableOpenItem> itemsById, DateOnly paidAt, string runNumber, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(row);
        ArgumentNullException.ThrowIfNull(offsets);
        ArgumentNullException.ThrowIfNull(itemsById);
        return PayInvoiceCoreAsync(item, row, offsets, itemsById, paidAt, runNumber, cancellationToken);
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

    private async Task<PassiveInvoice> PayInvoiceCoreAsync(PayableOpenItem item, PayablePaymentRunItem row, IReadOnlyList<PayablePaymentRunOffset> offsets, IReadOnlyDictionary<Guid, PayableOpenItem> itemsById, DateOnly paidAt, string runNumber, CancellationToken cancellationToken)
    {
        var invoice = await LoadAsync(item.PassiveInvoiceId, cancellationToken).ConfigureAwait(false)
            ?? throw PayableErrors.ItemNotFound();
        if (row.CashAmount > 0m)
        {
            await RecordAsync(invoice, row.CashAmount, SupplierPayment.PaymentType, new PaymentStamp(paidAt, runNumber, PaymentNotes, OffsetInvoiceId: null), cancellationToken).ConfigureAwait(false);
        }

        if (row.SkontoAmount > 0m)
        {
            await RecordAsync(invoice, row.SkontoAmount, SupplierPayment.CashDiscountType, new PaymentStamp(paidAt, runNumber, DiscountNotes, OffsetInvoiceId: null), cancellationToken).ConfigureAwait(false);
        }

        foreach (var offset in offsets)
        {
            var credit = itemsById.GetValueOrDefault(offset.CreditItemId);
            var creditInvoice = await LoadAsync(credit?.PassiveInvoiceId, cancellationToken).ConfigureAwait(false);
            await RecordAsync(invoice, offset.Amount, SupplierPayment.CreditOffsetType, new PaymentStamp(paidAt, runNumber, OffsetNotes, creditInvoice?.Id), cancellationToken).ConfigureAwait(false);
            if (creditInvoice is not null)
            {
                await RecordAsync(creditInvoice, offset.Amount, SupplierPayment.CreditUsedType, new PaymentStamp(paidAt, runNumber, "Offset against " + invoice.InvoiceNumber, invoice.Id), cancellationToken).ConfigureAwait(false);
            }
        }

        return invoice;
    }

    private sealed record PaymentStamp(DateOnly PaidAt, string Reference, string Notes, Guid? OffsetInvoiceId);
}
