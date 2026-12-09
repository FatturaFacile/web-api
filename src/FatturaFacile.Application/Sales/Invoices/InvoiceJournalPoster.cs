// <copyright file="InvoiceJournalPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Books the ledger entry of an issued sales document (Laravel "InvoiceAccountingListener" and "CreditNoteAccountingListener"):
/// invoices and debit notes through <see cref="SalesInvoiceJournalLines"/>, credit notes through
/// <see cref="CreditNoteJournalLines"/> and self-invoices through <see cref="SelfInvoiceJournalLines"/>. Proformas book nothing.
/// The entry goes through <see cref="LedgerSourcePoster"/>, so a document is booked once; a missing or closed fiscal period or a
/// lock refuses the issue with a 422 error.
/// </summary>
/// <param name="poster">The ledger source poster.</param>
/// <param name="periods">The fiscal period resolver.</param>
/// <param name="sales">The lines of invoices and debit notes.</param>
/// <param name="creditNotes">The lines of credit notes.</param>
/// <param name="selfInvoices">The lines of self-invoices.</param>
public sealed class InvoiceJournalPoster(
    LedgerSourcePoster poster,
    FiscalPeriodResolver periods,
    SalesInvoiceJournalLines sales,
    CreditNoteJournalLines creditNotes,
    SelfInvoiceJournalLines selfInvoices) : IInvoiceJournalPoster
{
    /// <inheritdoc/>
    public Task PrepareAsync(Invoice invoice, IReadOnlyList<InvoiceItem> items, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        ArgumentNullException.ThrowIfNull(items);

        // Building the lines resolves, and creates on first use, every account the entry needs.
        return invoice.IsProforma ? Task.CompletedTask : BuildAsync(invoice, items, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<Guid?> PostAsync(Invoice invoice, IReadOnlyList<InvoiceItem> items, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        ArgumentNullException.ThrowIfNull(items);
        return invoice.IsProforma ? Task.FromResult<Guid?>(null) : PostCoreAsync(invoice, items, cancellationToken);
    }

    private static (string Source, string Prefix, string Description) HeaderOf(Invoice invoice)
    {
        if (invoice.IsCreditNote)
        {
            return (JournalTypes.CreditNoteSource, "CN-GL", "Credit Note GL Posting: ");
        }

        return invoice.IsSelfInvoice
            ? (JournalTypes.SalesInvoiceSource, "AF-INV", "Self-invoice GL Posting: ")
            : (JournalTypes.SalesInvoiceSource, "AR-INV", "Sales Invoicing GL Posting: ");
    }

    private Task<IReadOnlyList<JournalPostingLine>> BuildAsync(Invoice invoice, IReadOnlyList<InvoiceItem> items, CancellationToken cancellationToken)
    {
        return (invoice.IsCreditNote, invoice.IsSelfInvoice) switch
        {
            (true, _) => creditNotes.BuildAsync(invoice, items, cancellationToken),
            (_, true) => selfInvoices.BuildAsync(invoice, items, cancellationToken),
            _ => sales.BuildAsync(invoice, items, cancellationToken),
        };
    }

    private async Task<Guid?> PostCoreAsync(Invoice invoice, IReadOnlyList<InvoiceItem> items, CancellationToken cancellationToken)
    {
        var lines = await BuildAsync(invoice, items, cancellationToken).ConfigureAwait(false);
        if (lines.Count == 0)
        {
            // A self-invoice without an entry still has to be dated inside an open period.
            if (invoice.IsSelfInvoice)
            {
                _ = await periods.ForDateAsync(invoice.Date, cancellationToken).ConfigureAwait(false);
            }

            return null;
        }

        var (source, prefix, description) = HeaderOf(invoice);
        var posted = await poster.PostAsync(
            new SourcePosting(source, invoice.Id, invoice.Date, description + invoice.InvoiceNumber, lines, invoice.InvoiceNumber, SourcePosting.NewEntryNumber(prefix)),
            cancellationToken).ConfigureAwait(false);
        return posted.Entry.Id;
    }
}
