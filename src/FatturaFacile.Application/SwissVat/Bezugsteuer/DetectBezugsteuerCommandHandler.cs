// <copyright file="DetectBezugsteuerCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.SwissVat.Setup;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissVat;
using MediatR;

namespace FatturaFacile.Application.SwissVat.Bezugsteuer;

/// <summary>
/// Handles <see cref="DetectBezugsteuerCommand"/>: a supplier invoice of the period that charged no VAT and comes from a supplier
/// outside Switzerland and Liechtenstein (<see cref="BezugsteuerDetector"/>) becomes a "detected" entry, once. The service category
/// is inferred from the invoice lines; the amount of a foreign currency uses the exchange rate of the invoice (1 when it has none).
/// The entries that exist already for an invoice are kept as they are.
/// </summary>
/// <param name="invoices">The supplier invoice repository.</param>
/// <param name="invoiceLines">The supplier invoice line repository.</param>
/// <param name="contacts">The contact repository.</param>
/// <param name="entries">The reverse-charge entry repository.</param>
/// <param name="configProvider">The Swiss VAT configuration provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DetectBezugsteuerCommandHandler(
    IRepository<PassiveInvoice> invoices,
    IRepository<PassiveInvoiceLine> invoiceLines,
    IRepository<Contact> contacts,
    IRepository<SwissVatBezugsteuerEntry> entries,
    SwissVatConfigProvider configProvider,
    IUnitOfWork unitOfWork) : IRequestHandler<DetectBezugsteuerCommand, IReadOnlyList<SwissVatBezugsteuerDto>>
{
    /// <summary>
    /// The type of the source document of an entry detected on a supplier invoice.
    /// </summary>
    public const string SourceType = "passive_invoice";

    /// <inheritdoc/>
    public Task<IReadOnlyList<SwissVatBezugsteuerDto>> Handle(DetectBezugsteuerCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string InvoiceText(PassiveInvoice invoice, IReadOnlyList<PassiveInvoiceLine> lines)
    {
        var text = string.Join("; ", lines.OrderBy(static l => l.LineNumber).Select(static l => l.Description).Where(static d => !string.IsNullOrWhiteSpace(d)));
        var fallback = string.Create(CultureInfo.InvariantCulture, $"Invoice {invoice.InvoiceNumber}");
        var chosen = string.IsNullOrWhiteSpace(text) ? fallback : text;
        return chosen.Length > SwissVatBezugsteuerEntry.TextMaxLength ? chosen[..SwissVatBezugsteuerEntry.TextMaxLength] : chosen;
    }

    private static SwissVatBezugsteuerEntry? Detect(PassiveInvoice invoice, Contact supplier, IReadOnlyList<PassiveInvoiceLine> lines, SwissVatConfigValues settings)
    {
        if (!BezugsteuerDetector.IsSubjectToBezugsteuer(supplier.Country, invoice.TotalTax))
        {
            return null;
        }

        var isHomeCurrency = string.Equals(invoice.Currency, SwissVatVocabulary.DefaultCurrency, StringComparison.OrdinalIgnoreCase);
        var rate = isHomeCurrency ? 1m : invoice.ExchangeRate is > 0m ? invoice.ExchangeRate.Value : 1m;
        var netChf = Math.Round(invoice.TotalNet * rate, 2, MidpointRounding.AwayFromZero);
        var text = InvoiceText(invoice, lines);
        var figures = BezugsteuerCalculator.Compute(netChf, invoice.Date, requestedRate: null, settings);
        var reason = string.Create(CultureInfo.InvariantCulture, $"Supplier in {supplier.Country} charged no Swiss VAT on invoice {invoice.InvoiceNumber}");
        return new SwissVatBezugsteuerEntry(new SwissVatBezugsteuerValues(
            SourceType,
            invoice.Id,
            supplier.Id,
            supplier.DisplayName,
            supplier.Country,
            supplier.VatNumber,
            invoice.InvoiceNumber,
            invoice.Date,
            BezugsteuerCalculator.CategoryKey(BezugsteuerDetector.InferCategory(text)),
            text,
            invoice.Currency,
            invoice.TotalNet,
            rate,
            netChf,
            figures.RatePercent,
            figures.TaxAmountChf,
            figures.DeductibleInputTaxChf,
            figures.AfcBox,
            SwissVatVocabulary.SourceAuto,
            reason));
    }

    private async Task<IReadOnlyList<SwissVatBezugsteuerDto>> HandleCoreAsync(DetectBezugsteuerCommand command, CancellationToken cancellationToken)
    {
        var from = command.PeriodFrom.GetValueOrDefault();
        var to = command.PeriodTo.GetValueOrDefault();
        var settings = await configProvider.ValuesAsync(cancellationToken).ConfigureAwait(false);
        var candidates = (await invoices.ListAsync(i => i.Date >= from && i.Date <= to && i.TotalTax == 0m && i.TotalNet > 0m, cancellationToken).ConfigureAwait(false))
            .Where(static i => !i.IsCreditNote)
            .ToList();
        if (candidates.Count == 0)
        {
            return [];
        }

        var invoiceIds = candidates.Select(static i => i.Id).ToList();
        var supplierIds = candidates.Select(static i => i.SupplierId).Distinct().ToList();
        var suppliers = (await contacts.ListAsync(c => supplierIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(static c => c.Id);
        var lines = (await invoiceLines.ListAsync(l => invoiceIds.Contains(l.PassiveInvoiceId), cancellationToken).ConfigureAwait(false)).ToLookup(static l => l.PassiveInvoiceId);
        var knownIds = invoiceIds.Select(static id => (Guid?)id).ToList();
        var known = (await entries.ListAsync(e => e.SourceDocumentType == SourceType && knownIds.Contains(e.SourceDocumentId), cancellationToken).ConfigureAwait(false))
            .Select(static e => e.SourceDocumentId)
            .ToHashSet();
        List<SwissVatBezugsteuerEntry> created = [];
        foreach (var invoice in candidates.Where(i => !known.Contains(i.Id) && suppliers.ContainsKey(i.SupplierId)).OrderBy(static i => i.Date).ThenBy(static i => i.InvoiceNumber, StringComparer.Ordinal))
        {
            var entry = Detect(invoice, suppliers[invoice.SupplierId], lines[invoice.Id].ToList(), settings);
            if (entry is not null)
            {
                created.Add(entry);
                await entries.AddAsync(entry, cancellationToken).ConfigureAwait(false);
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return [.. created.Select(SwissVatBezugsteuerDto.From)];
    }
}
