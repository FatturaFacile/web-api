// <copyright file="PaymentImportBooker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Banking.Statements;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.PaymentImports;

/// <summary>
/// Books the credits of a bank statement as payments of invoices (Laravel "ImportBankPayments::book", "matchManually" and
/// "recordWithheldFee" over "RecordPayment"): a payment cannot be recorded on a proforma or above the outstanding balance, the
/// paid total and the payment status of the invoice follow, and the fee the bank kept out of the credit closes the invoice as
/// a separate "bank_fee" payment. When the company has a default bank account that is linked to a ledger account, the receipt is
/// booked through <see cref="IInvoicePaymentJournalPoster"/> (debit the bank, credit the receivables of the customer); the
/// statement does not name its account, so the default bank account is the cash side. A ledger refusal (closed period, missing
/// role account) is not swallowed as a note: it rejects the whole request.
/// </summary>
/// <param name="invoices">The invoice repository.</param>
/// <param name="payments">The payment repository.</param>
/// <param name="events">The document timeline.</param>
/// <param name="calendar">The calendar of the active tenant.</param>
/// <param name="bankAccounts">The bank ledger account resolver.</param>
/// <param name="journal">The ledger entry of a receipt.</param>
public sealed class PaymentImportBooker(
    IRepository<Invoice> invoices,
    IRepository<InvoicePayment> payments,
    IDocumentEventRecorder events,
    ITenantCalendar calendar,
    IBankLedgerAccountResolver bankAccounts,
    IInvoicePaymentJournalPoster journal)
{
    private const int ReferenceMaxLength = InvoicePayment.ReferenceMaxLength;
    private const string InvoiceField = "invoice";

    /// <summary>
    /// Records a payment on an invoice from a credit; nothing is saved.
    /// </summary>
    /// <param name="invoice">The tracked invoice.</param>
    /// <param name="line">The credit.</param>
    /// <param name="entryReference">The reference of the booking in the books of the bank, used when the credit has no structured reference.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The payment, tracked for insertion.</returns>
    /// <exception cref="RequestValidationException">The invoice is a proforma or the credit exceeds the outstanding balance.</exception>
    public Task<InvoicePayment> RecordAsync(Invoice invoice, PaymentImportLine line, string? entryReference, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        ArgumentNullException.ThrowIfNull(line);
        return RecordAndPostAsync(invoice, line, entryReference, cancellationToken);
    }

    /// <summary>
    /// Books a credit on an invoice: the payment, then the fee the bank withheld. A credit that cannot be booked keeps its
    /// status and gets a note that tells why.
    /// </summary>
    /// <param name="invoice">The tracked invoice.</param>
    /// <param name="line">The credit.</param>
    /// <param name="entryReference">The reference of the booking in the books of the bank.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the credit was booked.</returns>
    public Task<bool> BookAsync(Invoice invoice, PaymentImportLine line, string? entryReference, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        ArgumentNullException.ThrowIfNull(line);
        return BookCoreAsync(invoice, line, entryReference, cancellationToken);
    }

    private static string? Truncate(string? value, int length) =>
        value is null || value.Length <= length ? value : value[..length];

    private static string PaymentNote(PaymentImportLine line) => "Bank import: " + (line.RemittanceInfo ?? line.DebtorName ?? string.Empty);

    private async Task<InvoicePayment> RecordAndPostAsync(Invoice invoice, PaymentImportLine line, string? entryReference, CancellationToken cancellationToken)
    {
        var payment = await RecordCoreAsync(invoice, line, line.Amount, bankFee: false, entryReference, cancellationToken).ConfigureAwait(false);
        await PostReceiptAsync(invoice, payment, cancellationToken).ConfigureAwait(false);
        return payment;
    }

    private async Task PostReceiptAsync(Invoice invoice, InvoicePayment payment, CancellationToken cancellationToken)
    {
        if (await bankAccounts.DefaultLedgerAccountAsync(cancellationToken).ConfigureAwait(false) is not { } bank)
        {
            return;
        }

        payment.SetBankAccount(bank);
        payment.LinkJournalEntry(await journal.PostAsync(invoice, payment, bank, cancellationToken).ConfigureAwait(false));
    }

    private async Task<bool> BookCoreAsync(Invoice invoice, PaymentImportLine line, string? entryReference, CancellationToken cancellationToken)
    {
        if (!string.Equals(invoice.Currency, line.Currency, StringComparison.Ordinal))
        {
            line.SetNote($"Currency mismatch with invoice {invoice.InvoiceNumber}.");
            return false;
        }

        InvoicePayment payment;
        try
        {
            payment = await RecordCoreAsync(invoice, line, line.Amount, bankFee: false, entryReference, cancellationToken).ConfigureAwait(false);
            await RecordWithheldFeeAsync(invoice, line, entryReference, cancellationToken).ConfigureAwait(false);
        }
        catch (RequestValidationException exception)
        {
            line.SetNote($"Invoice {invoice.InvoiceNumber}: {string.Join(' ', exception.Errors.Values.SelectMany(messages => messages))}");
            return false;
        }

        await PostReceiptAsync(invoice, payment, cancellationToken).ConfigureAwait(false);
        line.Match(invoice.Id, payment.Id);
        return true;
    }

    private async Task RecordWithheldFeeAsync(Invoice invoice, PaymentImportLine line, string? entryReference, CancellationToken cancellationToken)
    {
        if (line.FeeAmount <= 0)
        {
            return;
        }

        var balance = invoice.OutstandingAmount;
        if (balance > 0)
        {
            _ = await RecordCoreAsync(invoice, line, Math.Min(line.FeeAmount, balance), bankFee: true, entryReference, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task<InvoicePayment> RecordCoreAsync(Invoice target, PaymentImportLine line, decimal rawAmount, bool bankFee, string? entryReference, CancellationToken cancellationToken)
    {
        if (target.IsProforma)
        {
            throw RequestValidationException.ForField(InvoiceField, "Payments cannot be recorded on a proforma document.");
        }

        var amount = DocumentTotalsCalculator.Round(rawAmount);
        if (amount > target.OutstandingAmount)
        {
            throw RequestValidationException.ForField("amount", "Payment exceeds the outstanding balance.");
        }

        var paidAt = line.BookingDate ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var reference = line.Reference ?? entryReference;
        var payment = new InvoicePayment(target.Id, amount, paidAt);
        payment.SetDetails(paymentMethod: null, Truncate(reference, ReferenceMaxLength), PaymentNote(line));
        if (bankFee)
        {
            payment.MarkAsBankFee();
        }

        await payments.AddAsync(payment, cancellationToken).ConfigureAwait(false);
        target.ApplyCollected(DocumentTotalsCalculator.Round(target.TotalPaid + amount));
        invoices.Update(target);
        await events.RecordAsync(
            DocumentTypes.Invoice,
            target.Id,
            "payment_recorded",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["amount"] = amount, ["payment_id"] = payment.Id },
            cancellationToken).ConfigureAwait(false);
        return payment;
    }
}
