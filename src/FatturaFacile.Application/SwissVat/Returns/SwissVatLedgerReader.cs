// <copyright file="SwissVatLedgerReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// Reads the source movements of a period like the Laravel reconciliation: the lines of the invoices (proformas and self-invoices
/// are not supplies) and the VAT of the supplier invoices, both converted to CHF with the exchange rate of the document. A credit
/// note counts negative.
/// </summary>
/// <param name="invoices">The invoice repository.</param>
/// <param name="items">The invoice line repository.</param>
/// <param name="supplierInvoices">The supplier invoice repository.</param>
public sealed class SwissVatLedgerReader(
    IRepository<Invoice> invoices,
    IRepository<InvoiceItem> items,
    IRepository<PassiveInvoice> supplierInvoices)
{
    /// <summary>
    /// Reads the movements of a period.
    /// </summary>
    /// <param name="from">The first day of the period.</param>
    /// <param name="to">The last day of the period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The sales and purchase lines.</returns>
    public async Task<SwissVatLedgerFlow> ReadAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var sales = await SalesAsync(from, to, cancellationToken).ConfigureAwait(false);
        var purchases = await PurchasesAsync(from, to, cancellationToken).ConfigureAwait(false);
        return new SwissVatLedgerFlow(sales, purchases);
    }

    private static decimal ToChf(decimal amount, decimal? exchangeRate) =>
        Math.Round(amount * (exchangeRate is > 0m ? exchangeRate.Value : 1m), 2, MidpointRounding.AwayFromZero);

    private static SwissVatPurchaseLineInput Purchase(PassiveInvoice invoice)
    {
        var sign = invoice.IsCreditNote ? -1m : 1m;
        return new SwissVatPurchaseLineInput(
            sign * ToChf(invoice.TotalNet, invoice.ExchangeRate),
            sign * ToChf(invoice.TotalTax, invoice.ExchangeRate));
    }

    private async Task<IReadOnlyList<SwissVatSaleLineInput>> SalesAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var documents = (await invoices.ListAsync(i => i.Date >= from && i.Date <= to, cancellationToken).ConfigureAwait(false))
            .Where(static i => !i.IsProforma && !i.IsSelfInvoice)
            .ToDictionary(static i => i.Id);
        if (documents.Count == 0)
        {
            return [];
        }

        var ids = documents.Keys.ToList();
        var lines = await items.ListAsync(l => ids.Contains(l.InvoiceId), cancellationToken).ConfigureAwait(false);
        return
        [
            .. lines.Select(l => new SwissVatSaleLineInput(
                ToChf(l.LineTotal, documents[l.InvoiceId].ExchangeRate),
                l.TaxRate,
                IsCreditNote: documents[l.InvoiceId].IsCreditNote)),
        ];
    }

    private async Task<IReadOnlyList<SwissVatPurchaseLineInput>> PurchasesAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var documents = await supplierInvoices.ListAsync(i => i.Date >= from && i.Date <= to && i.TotalTax > 0m, cancellationToken).ConfigureAwait(false);
        return [.. documents.Select(Purchase)];
    }
}
