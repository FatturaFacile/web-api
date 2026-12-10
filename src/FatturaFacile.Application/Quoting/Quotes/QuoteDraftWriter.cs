// <copyright file="QuoteDraftWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Quoting.Common;
using FatturaFacile.Application.Quoting.Snapshots;
using FatturaFacile.Domain.Quoting;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.Quoting.Quotes;

/// <summary>
/// Writes quote drafts (Laravel "QuoteDraftWriter"): the header, the replacement of the sections and lines keeping their
/// lineage, the reordering and the recalculation of the totals. The caller saves the unit of work.
/// </summary>
/// <param name="quotes">The quotes.</param>
/// <param name="sections">The sections.</param>
/// <param name="lines">The lines.</param>
/// <param name="tenants">The tenant of the request.</param>
/// <param name="clock">The clock.</param>
/// <param name="options">The quoting settings.</param>
public sealed class QuoteDraftWriter(
    IRepository<CpqQuote> quotes,
    IRepository<CpqQuoteSection> sections,
    IRepository<CpqQuoteLine> lines,
    ITenantProvider tenants,
    IDateTimeProvider clock,
    IOptions<QuotingOptions> options)
{
    /// <summary>
    /// Recomputes the totals of a revision from its rows.
    /// </summary>
    /// <param name="quote">The revision.</param>
    /// <param name="quoteSections">The sections.</param>
    /// <param name="quoteLines">The lines.</param>
    public static void Recalculate(CpqQuote quote, IReadOnlyList<CpqQuoteSection> quoteSections, IReadOnlyList<CpqQuoteLine> quoteLines)
    {
        ArgumentNullException.ThrowIfNull(quote);
        var totals = QuoteSnapshotBuilder.Build(quote, quoteSections, quoteLines).Totals;
        quote.SetTotals(totals.Net, totals.Tax, totals.Payable, totals.Cost, totals.MarginPercent);
    }

    /// <summary>
    /// Creates a draft: revision 1 with the next number of the year.
    /// </summary>
    /// <param name="command">The data.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The draft with its sections and lines.</returns>
    public Task<CpqQuoteAggregate> CreateAsync(SaveCpqQuoteCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        return CreateCoreAsync(command, cancellationToken);
    }

    /// <summary>
    /// Updates a draft; sections and lines, when sent, replace the existing ones.
    /// </summary>
    /// <param name="quote">The draft.</param>
    /// <param name="command">The data.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The draft with its sections and lines.</returns>
    public Task<CpqQuoteAggregate> UpdateAsync(CpqQuote quote, SaveCpqQuoteCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(quote);
        ArgumentNullException.ThrowIfNull(command);
        quote.AssertEditable();
        return UpdateCoreAsync(quote, command, cancellationToken);
    }

    /// <summary>
    /// Reorders the sections and the lines of a draft, also moving lines between sections.
    /// </summary>
    /// <param name="quote">The draft.</param>
    /// <param name="sectionOrder">The sections in their new order.</param>
    /// <param name="lineOrder">The lines in their new order with their section.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The draft with its sections and lines.</returns>
    public Task<CpqQuoteAggregate> ReorderAsync(CpqQuote quote, IReadOnlyList<Guid> sectionOrder, IReadOnlyList<(Guid Id, Guid? SectionId)> lineOrder, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(quote);
        ArgumentNullException.ThrowIfNull(sectionOrder);
        ArgumentNullException.ThrowIfNull(lineOrder);
        quote.AssertEditable();
        return ReorderCoreAsync(quote, sectionOrder, lineOrder, cancellationToken);
    }

    private static CpqQuoteHeader Merge(CpqQuoteHeader current, SaveCpqQuoteCommand command) =>
        current with
        {
            Jurisdiction = command.Jurisdiction.Or(current.Jurisdiction) ?? current.Jurisdiction,
            Locale = command.Locale.Or(current.Locale) ?? current.Locale,
            ContactId = command.ContactId.HasValue ? command.ContactId.Value : current.ContactId,
            SalesRepId = command.SalesRepId.HasValue ? command.SalesRepId.Value : current.SalesRepId,
            CustomerName = command.CustomerName.HasValue ? command.CustomerName.Value : current.CustomerName,
            CustomerEmail = command.CustomerEmail.HasValue ? command.CustomerEmail.Value : current.CustomerEmail,
            CustomerPhone = command.CustomerPhone.HasValue ? command.CustomerPhone.Value : current.CustomerPhone,
            BillingAddress = command.BillingAddress.HasValue ? command.BillingAddress.Value?.GetRawText() : current.BillingAddress,
            ShippingAddress = command.ShippingAddress.HasValue ? command.ShippingAddress.Value?.GetRawText() : current.ShippingAddress,
            Currency = command.Currency.Or(current.Currency) ?? current.Currency,
            ExchangeRate = command.ExchangeRate.Or(current.ExchangeRate) ?? current.ExchangeRate,
            ValidUntil = command.ValidUntil.HasValue ? command.ValidUntil.Value : current.ValidUntil,
            PaymentTerms = command.PaymentTerms.HasValue ? command.PaymentTerms.Value : current.PaymentTerms,
            Incoterms = command.Incoterms.HasValue ? command.Incoterms.Value : current.Incoterms,
            CoverLetter = command.CoverLetter.HasValue ? command.CoverLetter.Value : current.CoverLetter,
            TermsAndConditions = command.TermsAndConditions.HasValue ? command.TermsAndConditions.Value : current.TermsAndConditions,
            HeaderDiscountPercent = command.HeaderDiscountPercent.Or(current.HeaderDiscountPercent) ?? current.HeaderDiscountPercent,
            MinMarginPercent = command.MinMarginPercent.HasValue ? command.MinMarginPercent.Value : current.MinMarginPercent,
            AutoConvert = command.AutoConvert.Or(current.AutoConvert) ?? current.AutoConvert,
            AutoConvertTarget = command.AutoConvertTarget.HasValue ? command.AutoConvertTarget.Value : current.AutoConvertTarget,
            SignatureLevel = command.SignatureLevel.Or(current.SignatureLevel) ?? current.SignatureLevel,
        };

    private static CpqQuoteLineValues ToValues(CpqLineInput input)
    {
        var tiers = input.TierPrices.Value is { Count: > 0 } sent
            ? QuoteJson.Write(sent.Select(t => new QuoteTierPrice(t.MinQty.Value ?? 0m, t.UnitPrice.Value ?? 0m)))
            : null;
        return new CpqQuoteLineValues
        {
            SelectionMode = input.SelectionMode.Value ?? CpqSelectionModes.Mandatory,
            AlternativeGroup = input.AlternativeGroup.Value,
            IsDefaultSelected = input.IsDefaultSelected.Value ?? true,
            ProductId = input.ProductId.Value,
            Sku = input.Sku.Value,
            LongDescription = input.LongDescription.Value,
            Uom = input.Uom.Value,
            ResourceRole = input.ResourceRole.Value,
            Quantity = input.Quantity.Value ?? 1m,
            UnitPrice = input.UnitPrice.Value ?? 0m,
            UnitCost = input.UnitCost.Value ?? 0m,
            DiscountPercent = input.DiscountPercent.Value ?? 0m,
            DiscountFixed = input.DiscountFixed.Value ?? 0m,
            TierPrices = tiers,
            TaxRate = input.TaxRate.Value ?? 0m,
        };
    }

    private async Task<CpqQuoteAggregate> CreateCoreAsync(SaveCpqQuoteCommand command, CancellationToken cancellationToken)
    {
        var settings = options.Value;
        var year = clock.UtcNow.Year;
        var prefix = settings.NumberPrefix;
        var existing = await quotes.ListAsync(q => q.NumberPrefix == prefix && q.NumberYear == year && q.Revision == 1, cancellationToken).ConfigureAwait(false);
        var sequence = (existing.Count == 0 ? 0 : existing.Max(q => q.NumberSequence)) + 1;

        var quote = new CpqQuote(CpqQuoteNumber.Format(prefix, year, sequence), prefix, year, sequence);
        quote.AssignTenant(tenants.TenantId);
        quote.StartChain();
        quote.SetHeader(Merge(new CpqQuoteHeader(), command));
        var (newSections, newLines) = await ReplaceStructureAsync(quote, command.Sections.Value ?? [], command.Lines.Value ?? [], cancellationToken).ConfigureAwait(false);
        Recalculate(quote, newSections, newLines);
        await quotes.AddAsync(quote, cancellationToken).ConfigureAwait(false);
        return new CpqQuoteAggregate(quote, newSections, newLines);
    }

    private async Task<CpqQuoteAggregate> UpdateCoreAsync(CpqQuote quote, SaveCpqQuoteCommand command, CancellationToken cancellationToken)
    {
        quote.SetHeader(Merge(quote.ToHeader(), command));
        IReadOnlyList<CpqQuoteSection> currentSections;
        IReadOnlyList<CpqQuoteLine> currentLines;
        if (command.Sections.HasValue || command.Lines.HasValue)
        {
            (currentSections, currentLines) = await ReplaceStructureAsync(quote, command.Sections.Value ?? [], command.Lines.Value ?? [], cancellationToken).ConfigureAwait(false);
        }
        else
        {
            currentSections = await sections.ListAsync(s => s.QuoteId == quote.Id, cancellationToken).ConfigureAwait(false);
            currentLines = await lines.ListAsync(l => l.QuoteId == quote.Id, cancellationToken).ConfigureAwait(false);
        }

        Recalculate(quote, currentSections, currentLines);
        quotes.Update(quote);
        return new CpqQuoteAggregate(quote, currentSections, currentLines);
    }

    private async Task<CpqQuoteAggregate> ReorderCoreAsync(CpqQuote quote, IReadOnlyList<Guid> sectionOrder, IReadOnlyList<(Guid Id, Guid? SectionId)> lineOrder, CancellationToken cancellationToken)
    {
        var currentSections = await sections.ListAsync(s => s.QuoteId == quote.Id, cancellationToken).ConfigureAwait(false);
        var currentLines = await lines.ListAsync(l => l.QuoteId == quote.Id, cancellationToken).ConfigureAwait(false);
        for (var index = 0; index < sectionOrder.Count; index++)
        {
            var section = currentSections.FirstOrDefault(s => s.Id == sectionOrder[index]);
            if (section is not null)
            {
                section.MoveTo(index);
                sections.Update(section);
            }
        }

        for (var index = 0; index < lineOrder.Count; index++)
        {
            var line = currentLines.FirstOrDefault(l => l.Id == lineOrder[index].Id);
            if (line is not null)
            {
                line.MoveTo(lineOrder[index].SectionId, index);
                lines.Update(line);
            }
        }

        Recalculate(quote, currentSections, currentLines);
        quotes.Update(quote);
        return new CpqQuoteAggregate(quote, currentSections, currentLines);
    }

    private async Task<(IReadOnlyList<CpqQuoteSection> Sections, IReadOnlyList<CpqQuoteLine> Lines)> ReplaceStructureAsync(
        CpqQuote quote,
        IReadOnlyList<CpqSectionInput> sectionInputs,
        IReadOnlyList<CpqLineInput> lineInputs,
        CancellationToken cancellationToken)
    {
        quote.AssertEditable();
        var oldLines = await lines.ListAsync(l => l.QuoteId == quote.Id, cancellationToken).ConfigureAwait(false);
        var oldSections = await sections.ListAsync(s => s.QuoteId == quote.Id, cancellationToken).ConfigureAwait(false);
        var lineOrigins = oldLines.ToDictionary(l => l.Id, l => l.OriginId ?? l.Id);
        var sectionOrigins = oldSections.ToDictionary(s => s.Id, s => s.OriginId ?? s.Id);
        foreach (var line in oldLines)
        {
            lines.Remove(line);
        }

        foreach (var section in oldSections)
        {
            sections.Remove(section);
        }

        var newSections = new List<CpqQuoteSection>();
        var sectionIds = new Dictionary<string, Guid>(StringComparer.Ordinal);
        for (var index = 0; index < sectionInputs.Count; index++)
        {
            var input = sectionInputs[index];
            var section = new CpqQuoteSection(quote.Id, input.Title.Value!);
            section.AssignTenant(quote.TenantId);
            section.SetOrigin(input.Id.Value is { } id && sectionOrigins.TryGetValue(id, out var origin) ? origin : null);
            section.SetContent(input.Description.Value, input.PageBreakBefore.Value ?? false, input.DiscountPercent.Value ?? 0m);
            section.MoveTo(index);
            await sections.AddAsync(section, cancellationToken).ConfigureAwait(false);
            newSections.Add(section);
            sectionIds[input.Key.Value ?? index.ToString(System.Globalization.CultureInfo.InvariantCulture)] = section.Id;
        }

        var newLines = new List<CpqQuoteLine>();
        for (var index = 0; index < lineInputs.Count; index++)
        {
            var input = lineInputs[index];
            var line = new CpqQuoteLine(quote.Id, input.LineType.Value!, input.Description.Value!);
            line.AssignTenant(quote.TenantId);
            line.SetOrigin(input.Id.Value is { } id && lineOrigins.TryGetValue(id, out var origin) ? origin : null);
            line.SetValues(ToValues(input));
            Guid? sectionId = input.SectionKey.Value is { } key && sectionIds.TryGetValue(key, out var found) ? found : null;
            line.Place(sectionId, index);
            await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
            newLines.Add(line);
        }

        return (newSections, newLines);
    }
}
