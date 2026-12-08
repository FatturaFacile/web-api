// <copyright file="DetectBezugsteuerCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissVat.Setup;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissVat;
using MediatR;

namespace FatturaFacile.Application.SwissVat.Bezugsteuer;

/// <summary>
/// Handles <see cref="DetectBezugsteuerCommand"/>: a supplier invoice of the period that charged no VAT, and a posted
/// reverse-charge journal line, from a supplier outside Switzerland and Liechtenstein (<see cref="BezugsteuerDetector"/>) become a
/// "detected" entry, once per source document. The rate is the standard rate at the end of the period (a journal line keeps its
/// own); a foreign currency uses the exchange rate of the document (1 when it has none). Suppliers without a two letter country
/// and credit notes are skipped.
/// </summary>
/// <param name="invoices">The supplier invoice repository.</param>
/// <param name="invoiceLines">The supplier invoice line repository.</param>
/// <param name="journals">The journal entry repository.</param>
/// <param name="journalLines">The journal line repository.</param>
/// <param name="contacts">The contact repository.</param>
/// <param name="entries">The reverse-charge entry repository.</param>
/// <param name="configProvider">The Swiss VAT configuration provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DetectBezugsteuerCommandHandler(
    IRepository<PassiveInvoice> invoices,
    IRepository<PassiveInvoiceLine> invoiceLines,
    IRepository<JournalEntry> journals,
    IRepository<JournalLine> journalLines,
    IRepository<Contact> contacts,
    IRepository<SwissVatBezugsteuerEntry> entries,
    SwissVatConfigProvider configProvider,
    IUnitOfWork unitOfWork) : IRequestHandler<DetectBezugsteuerCommand, IReadOnlyList<SwissVatBezugsteuerDto>>
{
    /// <summary>
    /// The type of the source document of an entry detected on a supplier invoice.
    /// </summary>
    public const string SourceType = "passive_invoice";

    /// <summary>
    /// The type of the source document of an entry detected on a journal entry.
    /// </summary>
    public const string JournalSourceType = "journal_entry";

    /// <summary>
    /// The VAT treatment of a reverse-charge journal line.
    /// </summary>
    public const string ReverseChargeTreatment = "reverse_charge";

    /// <summary>
    /// The country assumed for a journal line without a supplier.
    /// </summary>
    public const string UnknownSupplierCountry = "DE";

    /// <inheritdoc/>
    public Task<IReadOnlyList<SwissVatBezugsteuerDto>> Handle(DetectBezugsteuerCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Cut(string text, int length) => text.Length > length ? text[..length] : text;

    private static string? CutOptional(string? text, int length) => text is null ? null : Cut(text, length);

    private static bool IsForeign(string country) =>
        country.Trim().Length == SwissVatBezugsteuerEntry.CountryLength && !SwissVatVocabulary.IsDomesticCountry(country);

    private static string InvoiceText(PassiveInvoice invoice, IReadOnlyList<PassiveInvoiceLine> lines)
    {
        var text = string.Join("; ", lines.OrderBy(static l => l.LineNumber).Select(static l => l.Description).Where(static d => !string.IsNullOrWhiteSpace(d)));
        return Cut(string.IsNullOrWhiteSpace(text) ? $"Invoice {invoice.InvoiceNumber}" : text, SwissVatBezugsteuerEntry.TextMaxLength);
    }

    private static SwissVatBezugsteuerEntry? FromInvoice(PassiveInvoice invoice, Contact supplier, IReadOnlyList<PassiveInvoiceLine> lines, DateOnly periodTo, SwissVatConfigValues settings)
    {
        var net = invoice.TotalNet > 0m ? invoice.TotalNet : invoice.TotalAmount;
        if (!BezugsteuerDetector.IsSubjectToBezugsteuer(supplier.Country, invoice.TotalTax) || !IsForeign(supplier.Country) || net <= 0m)
        {
            return null;
        }

        var rate = invoice.ExchangeRate is > 0m ? invoice.ExchangeRate.Value : 1m;
        var netChf = Math.Round(net * rate, 2, MidpointRounding.AwayFromZero);
        var text = InvoiceText(invoice, lines);
        var category = BezugsteuerDetector.InferCategory($"{supplier.DisplayName} {invoice.InvoiceNumber} {text}");
        var figures = BezugsteuerCalculator.Compute(netChf, periodTo, requestedRate: null, settings);
        return new SwissVatBezugsteuerEntry(new SwissVatBezugsteuerValues(
            SourceType,
            invoice.Id,
            supplier.Id,
            Cut(supplier.DisplayName, SwissVatBezugsteuerEntry.SupplierNameMaxLength),
            supplier.Country,
            CutOptional(supplier.VatNumber, SwissVatBezugsteuerEntry.VatNumberMaxLength),
            Cut(invoice.InvoiceNumber, SwissVatBezugsteuerEntry.InvoiceNumberMaxLength),
            invoice.Date,
            BezugsteuerCalculator.CategoryKey(category),
            text,
            invoice.Currency,
            net,
            rate,
            netChf,
            figures.RatePercent,
            figures.TaxAmountChf,
            figures.DeductibleInputTaxChf,
            figures.AfcBox,
            SwissVatVocabulary.SourceAuto,
            Cut($"Foreign supplier ({supplier.Country}) without domestic Swiss MWST", SwissVatBezugsteuerEntry.TextMaxLength)));
    }

    private static SwissVatBezugsteuerEntry? FromJournal(JournalEntry journal, JournalLine line, Contact? supplier, DateOnly periodTo, SwissVatConfigValues settings)
    {
        var country = supplier?.Country ?? UnknownSupplierCountry;
        if (!IsForeign(country) || line.VatBaseAmount <= 0m)
        {
            return null;
        }

        var rate = line.ExchangeRate > 0m ? line.ExchangeRate : 1m;
        var netChf = Math.Round(line.VatBaseAmount * rate, 2, MidpointRounding.AwayFromZero);
        var figures = BezugsteuerCalculator.Compute(netChf, periodTo, line.VatRatePercent is > 0m ? line.VatRatePercent : null, settings);
        return new SwissVatBezugsteuerEntry(new SwissVatBezugsteuerValues(
            JournalSourceType,
            journal.Id,
            supplier?.Id,
            Cut(supplier?.DisplayName ?? "Foreign Service Provider", SwissVatBezugsteuerEntry.SupplierNameMaxLength),
            country,
            CutOptional(supplier?.VatNumber, SwissVatBezugsteuerEntry.VatNumberMaxLength),
            Cut(string.IsNullOrWhiteSpace(journal.DocumentNumber) ? journal.EntryNumber : journal.DocumentNumber, SwissVatBezugsteuerEntry.InvoiceNumberMaxLength),
            journal.PostingDate,
            BezugsteuerCalculator.CategoryKey(BezugsteuerDetector.InferCategory(line.Description)),
            Cut(line.Description, SwissVatBezugsteuerEntry.TextMaxLength),
            SwissVatVocabulary.DefaultCurrency,
            line.VatBaseAmount,
            rate,
            netChf,
            figures.RatePercent,
            figures.TaxAmountChf,
            figures.DeductibleInputTaxChf,
            figures.AfcBox,
            SwissVatVocabulary.SourceAuto,
            "Journal reverse-charge line from foreign supplier"));
    }

    private async Task<IReadOnlyList<SwissVatBezugsteuerDto>> HandleCoreAsync(DetectBezugsteuerCommand command, CancellationToken cancellationToken)
    {
        var from = command.PeriodFrom.GetValueOrDefault();
        var to = command.PeriodTo.GetValueOrDefault();
        var settings = await configProvider.ValuesAsync(cancellationToken).ConfigureAwait(false);
        var created = await DetectInvoicesAsync(from, to, settings, cancellationToken).ConfigureAwait(false);
        created.AddRange(await DetectJournalsAsync(from, to, settings, cancellationToken).ConfigureAwait(false));
        foreach (var entry in created)
        {
            await entries.AddAsync(entry, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return [.. created.Select(SwissVatBezugsteuerDto.From)];
    }

    private async Task<HashSet<Guid?>> KnownSourcesAsync(string sourceType, List<Guid> ids, CancellationToken cancellationToken)
    {
        var candidates = ids.ConvertAll(static id => (Guid?)id);
        var known = await entries.ListAsync(e => e.SourceDocumentType == sourceType && candidates.Contains(e.SourceDocumentId), cancellationToken).ConfigureAwait(false);
        return [.. known.Select(static e => e.SourceDocumentId)];
    }

    private async Task<Dictionary<Guid, Contact>> ContactsAsync(List<Guid> ids, CancellationToken cancellationToken) =>
        (await contacts.ListAsync(c => ids.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(static c => c.Id);

    private async Task<List<SwissVatBezugsteuerEntry>> DetectInvoicesAsync(DateOnly from, DateOnly to, SwissVatConfigValues settings, CancellationToken cancellationToken)
    {
        var candidates = (await invoices.ListAsync(i => i.Date >= from && i.Date <= to && i.TotalTax <= 0m, cancellationToken).ConfigureAwait(false))
            .Where(static i => !i.IsCreditNote)
            .ToList();
        if (candidates.Count == 0)
        {
            return [];
        }

        var invoiceIds = candidates.ConvertAll(static i => i.Id);
        var suppliers = await ContactsAsync([.. candidates.Select(static i => i.SupplierId).Distinct()], cancellationToken).ConfigureAwait(false);
        var lines = (await invoiceLines.ListAsync(l => invoiceIds.Contains(l.PassiveInvoiceId), cancellationToken).ConfigureAwait(false)).ToLookup(static l => l.PassiveInvoiceId);
        var known = await KnownSourcesAsync(SourceType, invoiceIds, cancellationToken).ConfigureAwait(false);
        return
        [
            .. candidates
                .Where(i => !known.Contains(i.Id) && suppliers.ContainsKey(i.SupplierId))
                .OrderBy(static i => i.Date)
                .ThenBy(static i => i.InvoiceNumber, StringComparer.Ordinal)
                .Select(i => FromInvoice(i, suppliers[i.SupplierId], lines[i.Id].ToList(), to, settings))
                .OfType<SwissVatBezugsteuerEntry>(),
        ];
    }

    private async Task<List<SwissVatBezugsteuerEntry>> DetectJournalsAsync(DateOnly from, DateOnly to, SwissVatConfigValues settings, CancellationToken cancellationToken)
    {
        var lines = await journalLines.ListAsync(
            l => l.PostingDate >= from && l.PostingDate <= to && l.VatTreatment == ReverseChargeTreatment,
            cancellationToken).ConfigureAwait(false);
        if (lines.Count == 0)
        {
            return [];
        }

        var journalIds = lines.Select(static l => l.JournalEntryId).Distinct().ToList();
        var posted = (await journals.ListAsync(j => journalIds.Contains(j.Id) && j.Status == JournalStatuses.Posted, cancellationToken).ConfigureAwait(false))
            .ToDictionary(static j => j.Id);
        var partners = await ContactsAsync([.. lines.Where(static l => l.PartnerId is not null).Select(static l => l.PartnerId!.Value).Distinct()], cancellationToken).ConfigureAwait(false);
        var known = await KnownSourcesAsync(JournalSourceType, journalIds, cancellationToken).ConfigureAwait(false);

        // One entry per journal entry, taken from its first line that qualifies.
        return
        [
            .. lines
                .Where(l => posted.ContainsKey(l.JournalEntryId) && !known.Contains(l.JournalEntryId))
                .OrderBy(static l => l.PostingDate)
                .ThenBy(static l => l.LineNumber)
                .GroupBy(static l => l.JournalEntryId)
                .Select(g => g
                    .Select(l => FromJournal(posted[g.Key], l, l.PartnerId is { } partner ? partners.GetValueOrDefault(partner) : null, to, settings))
                    .FirstOrDefault(static e => e is not null))
                .OfType<SwissVatBezugsteuerEntry>(),
        ];
    }
}
