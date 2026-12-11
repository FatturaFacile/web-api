// <copyright file="CorrectiveNoteIssuer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.DeclarationsOfIntent;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.CreditNotes;

/// <summary>
/// Issues the credit note or the debit note of a posted invoice (Laravel "InvoicingService::issueCreditNote" and
/// "issueDebitNote"): the note goes to the customer of the invoice, takes its currency, exchange rate, jurisdiction, split
/// payment and reverse charge flags, points to it and is posted at once. A credit note is due today and cannot take the credited
/// total of the invoice above its total; a debit note is a standard invoice due thirty days after its date unless a due date is
/// given. A credit note gives back to the declaration of intent of the invoice what it cancels.
/// </summary>
/// <param name="invoices">The invoice repository.</param>
/// <param name="issuer">The service that numbers and issues a document.</param>
/// <param name="events">The document timeline.</param>
/// <param name="declarations">The declaration of intent consumer.</param>
public sealed class CorrectiveNoteIssuer(IRepository<Invoice> invoices, InvoiceIssuer issuer, IDocumentEventRecorder events, DeclarationOfIntentConsumer declarations)
{
    /// <summary>
    /// The error key of an original invoice that cannot be corrected.
    /// </summary>
    public const string OriginalField = "original_invoice_id";

    private const int DefaultDueDays = 30;

    /// <summary>
    /// Issues a note; nothing is saved.
    /// </summary>
    /// <param name="request">The note to issue.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The note, tracked for insertion.</returns>
    /// <exception cref="EntityNotFoundException">The original invoice does not exist.</exception>
    /// <exception cref="RequestValidationException">The original invoice is not a posted invoice, or a credit note goes beyond its total.</exception>
    public Task<Invoice> IssueAsync(CorrectiveNoteRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return IssueCoreAsync(request, cancellationToken);
    }

    /// <summary>
    /// Sets the attributes a note takes from the invoice it corrects.
    /// </summary>
    /// <param name="created">The note.</param>
    /// <param name="original">The corrected invoice.</param>
    /// <param name="request">The request.</param>
    /// <param name="credit">Whether the note is a credit note.</param>
    /// <param name="date">The document date.</param>
    internal static void Configure(Invoice created, Invoice original, CorrectiveNoteRequest request, bool credit, DateOnly date)
    {
        created.SetFiscalFlags(original.Jurisdiction, original.SplitPayment, original.ReverseCharge);
        created.SetDueDate(credit ? date : request.DueDate ?? date.AddDays(DefaultDueDays));
        created.SetLocale(original.Locale);
        created.SetNotes(request.Notes);
        created.SetSources(quoteId: null, salesOrderId: null, deliveryNoteId: null, proformaId: null, original.Id);
        created.SetVatNature(request.VatNature);
        var source = original.ExchangeRateSource ?? InvoiceExchangeRateSources.Document;
        if (original.ExchangeRateDate is { } rateDate)
        {
            created.FreezeExchangeRate(original.ExchangeRate, source, rateDate);
        }
        else
        {
            created.SetExchangeRate(original.ExchangeRate, source);
        }

        if (!credit)
        {
            created.SetPaymentDetails(original.PaymentTermId, original.PaymentMethod, original.PaymentTerms);
        }
    }

    private async Task<Invoice> IssueCoreAsync(CorrectiveNoteRequest request, CancellationToken cancellationToken)
    {
        var original = await invoices.GetByIdAsync(request.OriginalInvoiceId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Invoice), request.OriginalInvoiceId);
        if (!string.Equals(original.Status, InvoiceStatuses.Posted, StringComparison.Ordinal) || original.IsProforma || original.IsCreditNote)
        {
            throw RequestValidationException.ForField(OriginalField, "Only a posted invoice can be corrected by a credit note or a debit note.");
        }

        var credit = request.Kind == CorrectiveNoteKind.Credit;
        var date = request.Date ?? (await issuer.TodayAndDueAsync(cancellationToken).ConfigureAwait(false)).Today;
        var drafts = request.Items.Select(InvoiceLineDraft.From).ToList();
        var note = await issuer.IssueAsync(
            original.ContactId,
            credit ? InvoiceTypes.CreditNote : InvoiceTypes.Standard,
            date,
            original.Currency,
            created => Configure(created, original, request, credit, date),
            drafts,
            cancellationToken).ConfigureAwait(false);
        if (credit)
        {
            await declarations.ReleaseAsync(note, original, cancellationToken).ConfigureAwait(false);
        }

        await events.RecordAsync(
            DocumentTypes.Invoice,
            original.Id,
            credit ? "credit_note_issued" : "debit_note_issued",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["note_id"] = note.Id, ["note_number"] = note.InvoiceNumber },
            cancellationToken).ConfigureAwait(false);
        return note;
    }
}
