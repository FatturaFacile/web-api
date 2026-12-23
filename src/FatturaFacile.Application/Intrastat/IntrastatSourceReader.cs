// <copyright file="IntrastatSourceReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Intrastat;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Intrastat;

/// <summary>Reads the invoices of a period that are declared to INTRASTAT: those with a partner in another member state.</summary>
/// <param name="invoices">The sales invoices.</param>
/// <param name="invoiceItems">The rows of the sales invoices.</param>
/// <param name="passiveInvoices">The received invoices.</param>
/// <param name="passiveLines">The rows of the received invoices.</param>
/// <param name="contacts">The customers and suppliers.</param>
public sealed class IntrastatSourceReader(
    IRepository<Invoice> invoices,
    IRepository<InvoiceItem> invoiceItems,
    IRepository<PassiveInvoice> passiveInvoices,
    IRepository<PassiveInvoiceLine> passiveLines,
    IRepository<Contact> contacts)
{
    private const string BaseCurrency = "EUR";
    private const int VatMaxLength = 12;

    /// <summary>Reads the rows of a flow in a period.</summary>
    /// <param name="flow">The flow.</param>
    /// <param name="from">The first day of the period.</param>
    /// <param name="to">The last day of the period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rows.</returns>
    public Task<IntrastatSourceBatch> ReadAsync(string flow, DateOnly from, DateOnly to, CancellationToken cancellationToken) =>
        string.Equals(flow, IntrastatFlows.Sales, StringComparison.Ordinal)
            ? ReadSalesAsync(from, to, cancellationToken)
            : ReadPurchasesAsync(from, to, cancellationToken);

    private static string? VatOf(Contact partner)
    {
        var cleaned = string.Concat((partner.VatNumber ?? string.Empty).Where(char.IsAsciiLetterOrDigit)).ToUpperInvariant();
        if (cleaned.Length > 2 && char.IsAsciiLetter(cleaned[0]) && char.IsAsciiLetter(cleaned[1]))
        {
            cleaned = cleaned[2..];
        }

        return cleaned.Length == 0 ? null : cleaned[..Math.Min(cleaned.Length, VatMaxLength)];
    }

    /// <summary>Allegato XI: whole euro, and an amount below 0.50 euro is reported as 1.</summary>
    /// <param name="amount">The amount.</param>
    /// <returns>The whole euro, without sign.</returns>
    private static long Whole(decimal amount)
    {
        var value = Math.Abs(amount);
        return value is > 0m and < 0.5m ? 1 : (long)Math.Round(value, 0, MidpointRounding.AwayFromZero);
    }

    private static string? Cn8Of(string? code)
    {
        var digits = string.Concat((code ?? string.Empty).Where(char.IsAsciiDigit));
        return digits.Length >= 8 ? digits[..8] : null;
    }

    private static string? CountryOf(string? country) =>
        country is { Length: 2 } && char.IsAsciiLetter(country[0]) && char.IsAsciiLetter(country[1]) ? country.ToUpperInvariant() : null;

    private static (long Eur, long Currency) Amounts(decimal lineTotal, string currency, decimal? rate)
    {
        var inCurrency = Whole(lineTotal);
        var inEuro = string.Equals(currency, BaseCurrency, StringComparison.OrdinalIgnoreCase) ? inCurrency : Whole(lineTotal * (rate ?? 1m));
        return (inEuro, inCurrency);
    }

    private async Task<Dictionary<Guid, Contact>> PartnersAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        if (ids.Count == 0)
        {
            return [];
        }

        var rows = await contacts.ListAsync(c => ids.Contains(c.Id), cancellationToken).ConfigureAwait(false);
        return rows.Where(c => IntrastatCountries.IsPartner(IntrastatCountries.ToMemberState(c.Country))).ToDictionary(c => c.Id);
    }

    private async Task<IntrastatSourceBatch> ReadSalesAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var found = await invoices.ListAsync(
            i => i.Status == InvoiceStatuses.Posted && i.InvoiceType != InvoiceTypes.Proforma && i.Date >= from && i.Date <= to,
            cancellationToken).ConfigureAwait(false);
        var partners = await PartnersAsync([.. found.Select(i => i.ContactId).Distinct()], cancellationToken).ConfigureAwait(false);
        var documents = found.Where(i => partners.ContainsKey(i.ContactId)).OrderBy(i => i.Date).ThenBy(i => i.InvoiceNumber, StringComparer.Ordinal).ToList();
        if (documents.Count == 0)
        {
            return new IntrastatSourceBatch(0, []);
        }

        var ids = documents.ConvertAll(i => i.Id);
        var items = await invoiceItems.ListAsync(i => ids.Contains(i.InvoiceId), cancellationToken).ConfigureAwait(false);
        var relatedIds = documents.Where(i => i.IsCreditNote && i.RelatedInvoiceId is not null).Select(i => i.RelatedInvoiceId!.Value).Distinct().ToList();
        var related = relatedIds.Count == 0
            ? []
            : (await invoices.ListAsync(i => relatedIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id, i => i.Date);
        var lines = new List<IntrastatSourceLine>();
        foreach (var document in documents)
        {
            var partner = partners[document.ContactId];
            var corrected = document.RelatedInvoiceId is { } relatedId && related.TryGetValue(relatedId, out var date) ? date : document.Date;
            foreach (var item in items.Where(i => i.InvoiceId == document.Id).OrderBy(i => i.Position))
            {
                var (eur, currency) = Amounts(item.LineTotal, document.Currency, document.ExchangeRate);
                lines.Add(new IntrastatSourceLine(
                    document.InvoiceNumber,
                    document.Date,
                    IntrastatCountries.ToMemberState(partner.Country)!,
                    VatOf(partner),
                    item.Description,
                    eur,
                    currency,
                    document.IsCreditNote,
                    corrected,
                    Cn8Of(item.TaricCode),
                    CountryOf(item.CountryOfOrigin),
                    document.Incoterm,
                    item.ProductId,
                    item.Quantity));
            }
        }

        return new IntrastatSourceBatch(documents.Count, lines);
    }

    private async Task<IntrastatSourceBatch> ReadPurchasesAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var found = await passiveInvoices.ListAsync(i => i.Date >= from && i.Date <= to, cancellationToken).ConfigureAwait(false);
        var partners = await PartnersAsync([.. found.Select(i => i.SupplierId).Distinct()], cancellationToken).ConfigureAwait(false);
        var documents = found.Where(i => partners.ContainsKey(i.SupplierId)).OrderBy(i => i.Date).ThenBy(i => i.InvoiceNumber, StringComparer.Ordinal).ToList();
        if (documents.Count == 0)
        {
            return new IntrastatSourceBatch(0, []);
        }

        var ids = documents.ConvertAll(i => i.Id);
        var rows = await passiveLines.ListAsync(l => ids.Contains(l.PassiveInvoiceId), cancellationToken).ConfigureAwait(false);
        var lines = new List<IntrastatSourceLine>();
        foreach (var document in documents)
        {
            var partner = partners[document.SupplierId];
            var credit = string.Equals(document.DocumentType, PassiveInvoiceStatuses.CreditNoteDocumentType, StringComparison.Ordinal);
            foreach (var row in rows.Where(l => l.PassiveInvoiceId == document.Id).OrderBy(l => l.LineNumber))
            {
                var (eur, currency) = Amounts(row.LineTotal, document.Currency, document.ExchangeRate);
                lines.Add(new IntrastatSourceLine(
                    document.InvoiceNumber,
                    document.Date,
                    IntrastatCountries.ToMemberState(partner.Country)!,
                    VatOf(partner),
                    row.Description,
                    eur,
                    currency,
                    credit,
                    document.Date,
                    Cn8: null,
                    OriginCountry: null,
                    DeliveryTerm: null,
                    Quantity: row.Quantity ?? 0m));
            }
        }

        return new IntrastatSourceBatch(documents.Count, lines);
    }
}
