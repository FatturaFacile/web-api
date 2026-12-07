// <copyright file="InvoiceJournalPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Books the ledger entry of an issued sales document (Laravel "InvoicePostingService"). An invoice or debit note debits the trade
/// receivables account (the line carries the customer and the due date, so it opens the open item that the receipts settle) and
/// credits the sales revenue account, one line per document line so the competence dates reach the ledger, and the output VAT
/// account. A split payment document is owed net of the VAT, which the customer pays to the revenue office, so the receivable and
/// the output VAT are both left out. A credit note books the mirror image. Proformas and self invoices (which are acquisitions) book
/// nothing. The entry goes through <see cref="LedgerSourcePoster"/>, so a document is booked once; a missing role account, fiscal
/// period or lock refuses the issue with a 422 error.
/// </summary>
/// <param name="poster">The ledger source poster.</param>
/// <param name="roles">The default posting accounts.</param>
/// <param name="items">The document lines.</param>
public sealed class InvoiceJournalPoster(LedgerSourcePoster poster, LedgerPostingAccounts roles, IRepository<InvoiceItem> items) : IInvoiceJournalPoster
{
    private const string CustomerPartner = "customer";

    /// <inheritdoc/>
    public Task<Guid?> PostAsync(Invoice invoice, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        return PostCoreAsync(invoice, cancellationToken);
    }

    private static JournalPostingLine Side(Invoice invoice, Guid account, decimal amount, bool debit, string description) => new()
    {
        AccountId = account,
        DebitAmount = debit ? amount : 0m,
        CreditAmount = debit ? 0m : amount,
        Currency = invoice.Currency,
        ExchangeRate = invoice.ExchangeRate,
        Description = description,
    };

    private async Task<Guid?> PostCoreAsync(Invoice invoice, CancellationToken cancellationToken)
    {
        if (invoice.IsProforma || invoice.IsSelfInvoice || invoice.TotalNet + invoice.TotalTax <= 0m)
        {
            return null;
        }

        var creditNote = invoice.IsCreditNote;
        var label = (creditNote ? "Credit note " : "Invoice ") + invoice.InvoiceNumber;
        var revenue = await roles.RequireAsync(PostingAccountRoles.SalesRevenue, cancellationToken).ConfigureAwait(false);
        var receivables = await roles.RequireAsync(PostingAccountRoles.Receivables, cancellationToken).ConfigureAwait(false);
        List<JournalPostingLine> lines = [];
        var net = 0m;
        foreach (var item in (await items.ListAsync(i => i.InvoiceId == invoice.Id, cancellationToken).ConfigureAwait(false)).Where(i => i.LineTotal > 0m))
        {
            net += item.LineTotal;
            lines.Add(Side(invoice, revenue.Id, item.LineTotal, debit: creditNote, $"{label}: {item.Description}") with
            {
                CompetenceStartDate = item.CompetenceStartDate,
                CompetenceEndDate = item.CompetenceEndDate,
            });
        }

        if (net != invoice.TotalNet)
        {
            var difference = invoice.TotalNet - net;
            lines.Add(Side(invoice, revenue.Id, Math.Abs(difference), debit: creditNote == (difference > 0m), label));
        }

        var vat = invoice.SplitPayment ? 0m : invoice.TotalTax;
        if (vat > 0m)
        {
            var outputVat = await roles.RequireAsync(PostingAccountRoles.OutputVat, cancellationToken).ConfigureAwait(false);
            lines.Add(Side(invoice, outputVat.Id, vat, debit: creditNote, label + ": VAT") with { VatTaxAmount = vat, VatBaseAmount = invoice.TotalNet });
        }

        lines.Add(Side(invoice, receivables.Id, invoice.TotalNet + vat, debit: !creditNote, label) with
        {
            PartnerType = CustomerPartner,
            PartnerId = invoice.ContactId,
            DueDate = invoice.DueDate,
        });
        var source = creditNote ? JournalTypes.CreditNoteSource : JournalTypes.SalesInvoiceSource;
        var posted = await poster.PostAsync(new SourcePosting(source, invoice.Id, invoice.Date, label, lines, invoice.InvoiceNumber), cancellationToken).ConfigureAwait(false);
        return posted.Entry.Id;
    }
}
