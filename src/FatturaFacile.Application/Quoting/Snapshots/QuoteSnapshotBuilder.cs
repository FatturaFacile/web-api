// <copyright file="QuoteSnapshotBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Domain.Quoting;

namespace FatturaFacile.Application.Quoting.Snapshots;

/// <summary>
/// Builds the snapshot of a quote revision from its rows (Laravel "QuoteSnapshotBuilder"): the structure, the totals with
/// every optional line at its default selection and the VAT breakdown.
/// </summary>
public static class QuoteSnapshotBuilder
{
    private const decimal SwissCashRoundingStep = 0.05m;

    /// <summary>
    /// Gets the step the payable total is rounded to: five rappen for a Swiss quote in francs, none otherwise.
    /// </summary>
    /// <param name="quote">The quote.</param>
    /// <returns>The rounding step.</returns>
    public static decimal RoundingStep(CpqQuote quote)
    {
        ArgumentNullException.ThrowIfNull(quote);
        return string.Equals(quote.Jurisdiction, "CH", StringComparison.Ordinal) && string.Equals(quote.Currency, "CHF", StringComparison.Ordinal) ? SwissCashRoundingStep : 0m;
    }

    /// <summary>
    /// Builds the snapshot of the revision as it is now.
    /// </summary>
    /// <param name="quote">The quote revision.</param>
    /// <param name="sections">The sections.</param>
    /// <param name="lines">The lines.</param>
    /// <returns>The snapshot.</returns>
    public static QuoteSnapshot Build(CpqQuote quote, IReadOnlyList<CpqQuoteSection> sections, IReadOnlyList<CpqQuoteLine> lines)
    {
        ArgumentNullException.ThrowIfNull(quote);
        ArgumentNullException.ThrowIfNull(sections);
        ArgumentNullException.ThrowIfNull(lines);
        var orderedSections = sections.OrderBy(s => s.SortOrder).ToList();
        var origins = orderedSections.ToDictionary(s => s.Id, s => s.OriginId ?? s.Id);
        IReadOnlyList<QuoteSnapshotSection> snapshotSections = [.. orderedSections.Select(s => new QuoteSnapshotSection(s.Id, s.OriginId ?? s.Id, s.Title, s.Description, s.PageBreakBefore, s.DiscountPercent))];
        IReadOnlyList<QuoteSnapshotLine> snapshotLines = [.. lines.OrderBy(l => l.SortOrder).Select(l => ToLine(l, origins))];
        var priced = QuotePricingCalculator.Calculate(snapshotSections, snapshotLines, new Dictionary<Guid, bool>(), quote.HeaderDiscountPercent, RoundingStep(quote));
        return new QuoteSnapshot(ToHeader(quote), snapshotSections, snapshotLines, priced.Totals, priced.TaxBreakdown);
    }

    private static QuoteSnapshotHeader ToHeader(CpqQuote quote) =>
        new(
            quote.QuoteNumber,
            quote.Revision,
            quote.Currency,
            quote.Jurisdiction,
            quote.Locale,
            quote.ExchangeRate,
            quote.CustomerName,
            Address(quote.BillingAddress),
            Address(quote.ShippingAddress),
            quote.ValidUntil?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            quote.PaymentTerms,
            quote.Incoterms,
            quote.CoverLetter,
            quote.TermsAndConditions,
            quote.HeaderDiscountPercent,
            quote.SignatureLevel);

    private static QuoteSnapshotLine ToLine(CpqQuoteLine line, Dictionary<Guid, Guid> sectionOrigins) =>
        new(
            line.Id,
            line.OriginId ?? line.Id,
            line.SectionId,
            line.SectionId is { } sectionId ? sectionOrigins.GetValueOrDefault(sectionId, sectionId) : null,
            line.LineType,
            line.SelectionMode,
            line.AlternativeGroup,
            line.IsDefaultSelected,
            line.Sku,
            line.Description,
            line.LongDescription,
            line.Uom,
            line.ResourceRole,
            line.Quantity,
            line.UnitPrice,
            line.UnitCost,
            line.DiscountPercent,
            line.DiscountFixed,
            QuoteJson.ReadTiers(line.TierPrices),
            line.TaxRate,
            line.ProductId);

    private static JsonElement? Address(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }
}
