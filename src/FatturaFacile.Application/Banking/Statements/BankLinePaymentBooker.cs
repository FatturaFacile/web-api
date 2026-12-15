// <copyright file="BankLinePaymentBooker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Purchases.SupplierInvoices;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// Books a bank statement line as the payment of an invoice and undoes it again (Laravel "BankReconciliationService"): a credit
/// is a receipt of a customer invoice, a debit a payment of a supplier invoice. The payment keeps the id of the line, the paid
/// total and status of the invoice follow it, and the entry is booked through the receipt and payment posters once the invoice is
/// in the ledger. Business changes are not saved here (the ledger may save a standard account it creates).
/// </summary>
/// <param name="repositories">The repositories of the invoices and of their payments.</param>
/// <param name="supplierRecorder">The supplier payment recorder.</param>
/// <param name="invoiceJournal">The ledger entry of a receipt.</param>
/// <param name="supplierJournal">The ledger entry of a supplier payment.</param>
/// <param name="ledger">The ledger source poster, used to reverse the entries of a payment.</param>
/// <param name="events">The document timeline.</param>
/// <param name="calendar">The calendar of the active tenant.</param>
public sealed class BankLinePaymentBooker(
    BankingRepositories repositories,
    SupplierPaymentRecorder supplierRecorder,
    IInvoicePaymentJournalPoster invoiceJournal,
    ISupplierPaymentJournalPoster supplierJournal,
    LedgerSourcePoster ledger,
    IDocumentEventRecorder events,
    ITenantCalendar calendar)
{
    private const string InvoiceField = "invoice_id";
    private const string AmountField = "amount";
    private const int ReferenceMaxLength = 100;
    private const string UndoReason = "Bank statement line unmatched";

    /// <summary>
    /// Books a credit as a receipt of a customer invoice.
    /// </summary>
    /// <param name="line">The credit.</param>
    /// <param name="invoice">The tracked invoice.</param>
    /// <param name="handling">The difference handling, one of <see cref="BankingVocabulary.DifferenceHandlings"/>.</param>
    /// <param name="bankLedgerAccountId">The ledger account of the bank, if known.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The part of the line that the invoice absorbed.</returns>
    /// <exception cref="RequestValidationException">The invoice cannot be paid, is in another currency or the line exceeds its open amount.</exception>
    public Task<decimal> BookInvoiceAsync(BankStatementLine line, Invoice invoice, string handling, Guid? bankLedgerAccountId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(line);
        ArgumentNullException.ThrowIfNull(invoice);
        ArgumentNullException.ThrowIfNull(handling);
        return BookInvoiceCoreAsync(line, invoice, handling, bankLedgerAccountId, cancellationToken);
    }

    /// <summary>
    /// Books a debit as a payment of a supplier invoice.
    /// </summary>
    /// <param name="line">The debit.</param>
    /// <param name="invoice">The tracked supplier invoice.</param>
    /// <param name="handling">The difference handling, one of <see cref="BankingVocabulary.DifferenceHandlings"/>.</param>
    /// <param name="bankLedgerAccountId">The ledger account of the bank, if known.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The part of the line that the invoice absorbed.</returns>
    /// <exception cref="RequestValidationException">The invoice cannot be paid, is in another currency or the line exceeds its open amount.</exception>
    public Task<decimal> BookPassiveInvoiceAsync(BankStatementLine line, PassiveInvoice invoice, string handling, Guid? bankLedgerAccountId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(line);
        ArgumentNullException.ThrowIfNull(invoice);
        ArgumentNullException.ThrowIfNull(handling);
        return BookPassiveInvoiceCoreAsync(line, invoice, handling, bankLedgerAccountId, cancellationToken);
    }

    /// <summary>
    /// Removes the payments a line booked, reverses their ledger entries and restores the paid totals of the repositories.Invoices.
    /// </summary>
    /// <param name="line">The line.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the payments are removed.</returns>
    public Task UndoAsync(BankStatementLine line, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(line);
        return UndoCoreAsync(line, cancellationToken);
    }

    /// <summary>Books a receipt of a customer invoice with its bank commission, in the currency of the invoice.</summary>
    /// <param name="line">The statement line.</param>
    /// <param name="invoice">The invoice.</param>
    /// <param name="net">The money received.</param>
    /// <param name="fee">The commission that settles the rest, zero for none.</param>
    /// <param name="bankLedgerAccountId">The ledger account of the bank account.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The amount of the invoice that the line settled.</returns>
    public Task<decimal> BookSplitAsync(BankStatementLine line, Invoice invoice, decimal net, decimal fee, Guid? bankLedgerAccountId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(line);
        ArgumentNullException.ThrowIfNull(invoice);
        return SplitReceiptAsync(line, invoice, net, fee, bankLedgerAccountId, cancellationToken);
    }

    /// <summary>
    /// Books a payment of a supplier invoice in the currency of the invoice, with the discount that settles a tolerated shortfall and
    /// the bank commission, which never settles the invoice.
    /// </summary>
    /// <param name="line">The statement line.</param>
    /// <param name="invoice">The supplier invoice.</param>
    /// <param name="net">The money paid.</param>
    /// <param name="discount">The discount, zero for none.</param>
    /// <param name="bankFee">The bank commission, zero for none.</param>
    /// <param name="bankLedgerAccountId">The ledger account of the bank account.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The amount of the invoice that the line settled.</returns>
    public Task<decimal> BookSplitAsync(BankStatementLine line, PassiveInvoice invoice, decimal net, decimal discount, decimal bankFee, Guid? bankLedgerAccountId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(line);
        ArgumentNullException.ThrowIfNull(invoice);
        return SplitPaymentAsync(line, invoice, net, discount, bankFee, bankLedgerAccountId, cancellationToken);
    }

    private static string? Reference(BankStatementLine line)
    {
        var text = line.QrReference ?? line.Reference ?? line.EntryReference;
        return text is null || text.Length <= ReferenceMaxLength ? text : text[..ReferenceMaxLength];
    }

    private static string Note(BankStatementLine line) => "Bank statement: " + (line.Description ?? line.CounterpartName ?? string.Empty);

    private static decimal Payable(BankStatementLine line, decimal open, string handling)
    {
        RequireOutstanding(open);
        RequireWithinOpen(line, open, handling);
        return Math.Min(line.Amount, open);
    }

    private static void RequireOutstanding(decimal open)
    {
        if (open <= 0m)
        {
            throw RequestValidationException.ForField(InvoiceField, "The invoice has nothing outstanding.");
        }
    }

    private static void RequireWithinOpen(BankStatementLine line, decimal open, string handling)
    {
        if (string.Equals(handling, BankingVocabulary.DifferenceNone, StringComparison.Ordinal) && line.Amount > open)
        {
            throw RequestValidationException.ForField(AmountField, "Payment exceeds the outstanding balance.");
        }
    }

    private async Task<decimal> BookInvoiceCoreAsync(BankStatementLine line, Invoice invoice, string handling, Guid? bank, CancellationToken cancellationToken)
    {
        if (invoice.IsProforma || invoice.IsCreditNote)
        {
            throw RequestValidationException.ForField(InvoiceField, "Payments cannot be recorded on a proforma document or a credit note.");
        }

        if (!string.Equals(invoice.Currency, line.Currency, StringComparison.Ordinal))
        {
            throw RequestValidationException.ForField(InvoiceField, $"Currency mismatch with document {invoice.InvoiceNumber}.");
        }

        var open = invoice.OutstandingAmount;
        var paid = DocumentTotalsCalculator.Round(Payable(line, open, handling));
        var payment = await AddInvoicePaymentAsync(line, invoice, paid, bankFee: false, cancellationToken).ConfigureAwait(false);
        payment.SetBankAccount(bank);
        payment.LinkJournalEntry(await invoiceJournal.PostAsync(invoice, payment, bank, cancellationToken).ConfigureAwait(false));

        var rest = DocumentTotalsCalculator.Round(open - paid);
        if (string.Equals(handling, BankingVocabulary.DifferenceWriteOff, StringComparison.Ordinal) && rest > 0m)
        {
            var fee = await AddInvoicePaymentAsync(line, invoice, rest, bankFee: true, cancellationToken).ConfigureAwait(false);
            fee.LinkJournalEntry(await invoiceJournal.PostAsync(invoice, fee, bankAccountId: null, cancellationToken).ConfigureAwait(false));
        }

        return paid;
    }

    private async Task<InvoicePayment> AddInvoicePaymentAsync(BankStatementLine line, Invoice invoice, decimal amount, bool bankFee, CancellationToken cancellationToken)
    {
        var payment = new InvoicePayment(invoice.Id, amount, line.BookingDate);
        payment.SetDetails(paymentMethod: null, Reference(line), bankFee ? "Write-off of the difference (bank statement)" : Note(line));
        payment.LinkStatementLine(line.Id);
        if (bankFee)
        {
            payment.MarkAsBankFee();
        }

        await repositories.InvoicePayments.AddAsync(payment, cancellationToken).ConfigureAwait(false);
        invoice.ApplyCollected(DocumentTotalsCalculator.Round(invoice.TotalPaid + amount));
        repositories.Invoices.Update(invoice);
        await events.RecordAsync(
            DocumentTypes.Invoice,
            invoice.Id,
            "payment_recorded",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["amount"] = amount, ["payment_id"] = payment.Id },
            cancellationToken).ConfigureAwait(false);
        return payment;
    }

    private async Task<decimal> BookPassiveInvoiceCoreAsync(BankStatementLine line, PassiveInvoice invoice, string handling, Guid? bank, CancellationToken cancellationToken)
    {
        SupplierPaymentRecorder.AssertPayable(invoice);
        if (!string.Equals(invoice.Currency, line.Currency, StringComparison.Ordinal))
        {
            throw RequestValidationException.ForField(InvoiceField, $"Currency mismatch with document {invoice.InvoiceNumber}.");
        }

        var open = invoice.OpenAmount;
        var paid = DocumentTotalsCalculator.Round(Payable(line, open, handling));
        var payment = await supplierRecorder.RecordAsync(invoice, paid, line.BookingDate, SupplierPayment.PaymentType, Note(line), cancellationToken).ConfigureAwait(false);
        payment.SetDetails(invoice.Currency, Reference(line), Note(line));
        payment.LinkStatementLine(line.Id);
        _ = await supplierJournal.PostAsync(invoice, payment, bank, iban: null, cancellationToken).ConfigureAwait(false);

        var rest = DocumentTotalsCalculator.Round(open - paid);
        if (string.Equals(handling, BankingVocabulary.DifferenceWriteOff, StringComparison.Ordinal) && rest > 0m)
        {
            var writeOff = await supplierRecorder.RecordAsync(invoice, rest, line.BookingDate, SupplierPayment.CashDiscountType, "Write-off of the difference (bank statement)", cancellationToken).ConfigureAwait(false);
            writeOff.LinkStatementLine(line.Id);
            _ = await supplierJournal.PostAsync(invoice, writeOff, bankLedgerAccountId: null, iban: null, cancellationToken).ConfigureAwait(false);
        }

        await events.RecordAsync(
            DocumentTypes.PassiveInvoice,
            invoice.Id,
            "payment_recorded",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["amount"] = paid, ["payment_id"] = payment.Id },
            cancellationToken).ConfigureAwait(false);
        return paid;
    }

    private async Task UndoCoreAsync(BankStatementLine line, CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var receipts = await repositories.InvoicePayments.ListAsync(p => p.BankStatementLineId == line.Id, cancellationToken).ConfigureAwait(false);
        foreach (var receipt in receipts)
        {
            await ledger.ReverseSourceAsync(JournalTypes.CustomerPaymentSource, receipt.Id, receipt.PaidAt, today, UndoReason, cancellationToken).ConfigureAwait(false);
            var invoice = await repositories.Invoices.GetByIdAsync(receipt.InvoiceId, cancellationToken).ConfigureAwait(false);
            if (invoice is not null)
            {
                invoice.ApplyCollected(DocumentTotalsCalculator.Round(Math.Max(0m, invoice.TotalPaid - receipt.Amount)));
                repositories.Invoices.Update(invoice);
            }

            repositories.InvoicePayments.Remove(receipt);
        }

        var payments = await repositories.SupplierPayments.ListAsync(p => p.BankStatementLineId == line.Id, cancellationToken).ConfigureAwait(false);
        foreach (var payment in payments)
        {
            await ledger.ReverseSourceAsync(JournalTypes.SupplierPaymentSource, payment.Id, payment.PaidAt, today, UndoReason, cancellationToken).ConfigureAwait(false);
        }

        foreach (var invoiceId in payments.Select(static p => p.PassiveInvoiceId).Distinct())
        {
            var removed = payments.Where(p => p.PassiveInvoiceId == invoiceId).Select(static p => p.Id).ToHashSet();
            var invoice = await repositories.PassiveInvoices.GetByIdAsync(invoiceId, cancellationToken).ConfigureAwait(false);
            if (invoice is not null)
            {
                var stored = await repositories.SupplierPayments.ListAsync(p => p.PassiveInvoiceId == invoiceId, cancellationToken).ConfigureAwait(false);
                var remaining = stored
                    .Where(p => !removed.Contains(p.Id) && !string.Equals(p.Type, SupplierPayment.BankFeeType, StringComparison.Ordinal))
                    .Sum(static p => p.Amount);
                invoice.ApplyPaid(DocumentTotalsCalculator.Round(remaining));
                repositories.PassiveInvoices.Update(invoice);
            }
        }

        foreach (var payment in payments)
        {
            repositories.SupplierPayments.Remove(payment);
        }
    }

    private async Task<decimal> SplitReceiptAsync(BankStatementLine line, Invoice invoice, decimal net, decimal fee, Guid? bankLedgerAccountId, CancellationToken cancellationToken)
    {
        if (net > 0m)
        {
            var payment = await AddInvoicePaymentAsync(line, invoice, net, bankFee: false, cancellationToken).ConfigureAwait(false);
            payment.SetBankAccount(bankLedgerAccountId);
            payment.LinkJournalEntry(await invoiceJournal.PostAsync(invoice, payment, bankLedgerAccountId, cancellationToken).ConfigureAwait(false));
        }

        if (fee > 0m)
        {
            var charge = await AddInvoicePaymentAsync(line, invoice, fee, bankFee: true, cancellationToken).ConfigureAwait(false);
            charge.LinkJournalEntry(await invoiceJournal.PostAsync(invoice, charge, bankAccountId: null, cancellationToken).ConfigureAwait(false));
        }

        return Math.Max(0m, net) + Math.Max(0m, fee);
    }

    private async Task<decimal> SplitPaymentAsync(BankStatementLine line, PassiveInvoice invoice, decimal net, decimal discount, decimal bankFee, Guid? bankLedgerAccountId, CancellationToken cancellationToken)
    {
        SupplierPaymentRecorder.AssertPayable(invoice);
        var payment = await supplierRecorder.RecordAsync(invoice, net, line.BookingDate, SupplierPayment.PaymentType, Note(line), cancellationToken).ConfigureAwait(false);
        payment.SetDetails(invoice.Currency, Reference(line), Note(line));
        payment.LinkStatementLine(line.Id);
        _ = await supplierJournal.PostAsync(invoice, payment, bankLedgerAccountId, iban: null, cancellationToken).ConfigureAwait(false);
        foreach (var (amount, type) in new[] { (discount, SupplierPayment.CashDiscountType), (bankFee, SupplierPayment.BankFeeType) })
        {
            if (amount > 0m)
            {
                var extra = await supplierRecorder.RecordAsync(invoice, amount, line.BookingDate, type, Note(line), cancellationToken).ConfigureAwait(false);
                extra.LinkStatementLine(line.Id);
                _ = await supplierJournal.PostAsync(invoice, extra, bankLedgerAccountId: null, iban: null, cancellationToken).ConfigureAwait(false);
            }
        }

        await events.RecordAsync(
            DocumentTypes.PassiveInvoice,
            invoice.Id,
            "payment_recorded",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["amount"] = net, ["payment_id"] = payment.Id },
            cancellationToken).ConfigureAwait(false);
        return net + Math.Max(0m, discount);
    }
}
