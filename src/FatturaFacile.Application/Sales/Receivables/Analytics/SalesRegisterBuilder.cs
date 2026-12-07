// <copyright file="SalesRegisterBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Receivables.Analytics;

/// <summary>
/// Builds the sales register (Laravel "SalesReportService::salesRegister"): the posted invoices of a period, in date and
/// number order, credit notes with negative amounts, and the totals by currency. Laravel reads the VAT lines from the posted
/// journal entry of the invoice; here they are derived from the invoice items grouped by tax rate (the entry books the same
/// amounts), and the journal entry of a row is the one the issue of the invoice booked.
/// </summary>
/// <param name="invoices">The invoices.</param>
/// <param name="items">The invoice items.</param>
/// <param name="contacts">The contacts.</param>
public sealed class SalesRegisterBuilder(
    IRepository<Invoice> invoices,
    IRepository<InvoiceItem> items,
    IRepository<Contact> contacts)
{
    private const string CreditNoteType = "TD04";
    private const string DepositType = "TD02";
    private const string StandardType = "TD01";

    /// <summary>
    /// Gets the fiscal document type of an invoice: the one it carries, otherwise TD04 for a credit note, TD02 for a deposit
    /// and TD01.
    /// </summary>
    /// <param name="invoice">The invoice.</param>
    /// <returns>The code.</returns>
    public static string DocumentTypeOf(Invoice invoice)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        return invoice.DocumentType ?? Fallback(invoice);
    }

    /// <summary>
    /// Builds the register.
    /// </summary>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="documentType">Keeps only the documents of that fiscal type.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The register.</returns>
    public async Task<SalesRegisterDto> BuildAsync(DateOnly from, DateOnly to, string? documentType, CancellationToken cancellationToken)
    {
        const string posted = InvoiceStatuses.Posted;
        var documents = (await invoices.ListAsync(i => i.Status == posted && i.Date >= from && i.Date <= to, cancellationToken).ConfigureAwait(false))
            .Where(i => !i.IsProforma && (documentType is null || string.Equals(DocumentTypeOf(i), documentType, StringComparison.Ordinal)))
            .OrderBy(i => i.Date)
            .ThenBy(i => i.FiscalYear)
            .ThenBy(i => i.SequentialNumber)
            .ThenBy(i => i.InvoiceNumber, StringComparer.Ordinal)
            .ToList();
        var invoiceIds = documents.ConvertAll(i => i.Id);
        var customerIds = documents.Select(i => i.ContactId).Distinct().ToList();
        var lines = (await items.ListAsync(i => invoiceIds.Contains(i.InvoiceId), cancellationToken).ConfigureAwait(false)).ToLookup(i => i.InvoiceId);
        var customers = (await contacts.ListAsync(c => customerIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        var rows = documents.ConvertAll(i => ToRow(i, customers.GetValueOrDefault(i.ContactId), [.. lines[i.Id]]));
        var totals = rows
            .GroupBy(r => r.Currency, StringComparer.Ordinal)
            .Select(g => new SalesRegisterTotalDto(
                g.Key,
                g.Count(),
                ReceivablesMath.Round(g.Sum(r => r.TotalNet)),
                ReceivablesMath.Round(g.Sum(r => r.TotalTax)),
                ReceivablesMath.Round(g.Sum(r => r.TotalGross))))
            .ToList();
        return new SalesRegisterDto(from, to, rows, totals);
    }

    private static string Fallback(Invoice invoice) => (invoice.IsCreditNote, invoice.IsDeposit) switch
    {
        (true, _) => CreditNoteType,
        (_, true) => DepositType,
        _ => StandardType,
    };

    private static SalesRegisterRowDto ToRow(Invoice invoice, Contact? customer, List<InvoiceItem> lines)
    {
        var sign = invoice.IsCreditNote ? -1m : 1m;
        return new SalesRegisterRowDto(
            invoice.Id,
            invoice.InvoiceNumber,
            invoice.Date,
            DocumentTypeOf(invoice),
            invoice.ContactId,
            customer?.DisplayName,
            customer?.VatNumber,
            invoice.Currency,
            invoice.ExchangeRate,
            ReceivablesMath.Round(invoice.TotalNet * sign),
            ReceivablesMath.Round(invoice.TotalTax * sign),
            ReceivablesMath.Round(invoice.TotalGross * sign),
            JournalEntryId: invoice.JournalEntryId,
            VatLines(lines, sign));
    }

    private static List<SalesRegisterVatDto> VatLines(List<InvoiceItem> lines, decimal sign) =>
        [
            .. lines
                .GroupBy(l => l.TaxRate)
                .OrderBy(g => g.Key)
                .Select(g =>
                {
                    var taxable = ReceivablesMath.Round(g.Sum(l => l.LineTotal));
                    return new SalesRegisterVatDto(g.Key, ReceivablesMath.Round(taxable * sign), ReceivablesMath.Round(ReceivablesMath.Percent(taxable, g.Key) * sign));
                }),
        ];
}
