// <copyright file="PublicQuoteViewBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Pricing.Resolution;
using FatturaFacile.Application.Quoting.Common;
using FatturaFacile.Application.Quoting.Snapshots;
using FatturaFacile.Domain.Quoting;

namespace FatturaFacile.Application.Quoting.Portal;

/// <summary>
/// Builds the public view of a frozen proposal (Laravel "QuoteSnapshotBuilder::publicView"): the frozen snapshot priced again
/// with the choices of the customer, without cost and margin.
/// </summary>
public static class PublicQuoteViewBuilder
{
    /// <summary>
    /// Prices the frozen snapshot of a quote with the choices of the customer.
    /// </summary>
    /// <param name="quote">The frozen quote.</param>
    /// <param name="selections">The choices of the customer by line.</param>
    /// <returns>The snapshot and its prices.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The quote was never frozen.</exception>
    public static (QuoteSnapshot Snapshot, QuotePricing Pricing) Price(CpqQuote quote, IReadOnlyDictionary<Guid, bool> selections)
    {
        ArgumentNullException.ThrowIfNull(quote);
        ArgumentNullException.ThrowIfNull(selections);
        var snapshot = QuoteJson.ReadSnapshot(quote.FrozenSnapshot ?? throw QuotingErrors.InvalidLink());
        var priced = QuotePricingCalculator.Calculate(snapshot.Sections, snapshot.Lines, selections, snapshot.Header.HeaderDiscountPercent, QuoteSnapshotBuilder.RoundingStep(quote));
        return (snapshot, priced);
    }

    /// <summary>
    /// Builds the view.
    /// </summary>
    /// <param name="quote">The frozen quote.</param>
    /// <param name="selections">The choices of the customer by line.</param>
    /// <returns>The proposal.</returns>
    public static PublicProposalDto Build(CpqQuote quote, IReadOnlyDictionary<Guid, bool> selections)
    {
        ArgumentNullException.ThrowIfNull(quote);
        ArgumentNullException.ThrowIfNull(selections);
        var (snapshot, priced) = Price(quote, selections);
        var header = snapshot.Header;
        var included = QuotePricingCalculator.ResolveIncluded(snapshot.Lines, selections);

        var sections = snapshot.Sections
            .Select(s => new PublicProposalSectionDto(s.Id, s.Title, s.Description, s.PageBreakBefore, PricingMath.Format(priced.SectionSubtotals.GetValueOrDefault(s.Id), 2)))
            .ToList();
        var lines = snapshot.Lines
            .Select(l =>
            {
                var price = priced.Lines.GetValueOrDefault(l.Id);
                return new PublicProposalLineDto(
                    l.Id,
                    l.SectionId,
                    l.LineType,
                    l.SelectionMode,
                    l.AlternativeGroup,
                    l.Sku,
                    l.Description,
                    l.LongDescription,
                    l.Uom,
                    PricingMath.Format(l.Quantity, 4),
                    PricingMath.Format(price?.UnitPrice ?? l.UnitPrice, 4),
                    PricingMath.Format(l.TaxRate, 4),
                    included.GetValueOrDefault(l.Id),
                    PricingMath.Format(price?.Net ?? 0m, 2));
            })
            .ToList();
        var tax = priced.TaxBreakdown.Select(t => new PublicProposalTaxDto(PricingMath.Format(t.Rate, 4), PricingMath.Format(t.Net, 2), PricingMath.Format(t.Tax, 2))).ToList();
        var totals = priced.Totals;

        return new PublicProposalDto(
            quote.QuoteNumber,
            quote.Status,
            header.Currency,
            header.Locale,
            header.CustomerName,
            header.ValidUntil,
            header.PaymentTerms,
            header.Incoterms,
            header.CoverLetter,
            header.TermsAndConditions,
            header.SignatureLevel,
            sections,
            lines,
            tax,
            new PublicProposalTotalsDto(
                PricingMath.Format(totals.Net, 2),
                PricingMath.Format(totals.Tax, 2),
                PricingMath.Format(totals.Gross, 2),
                PricingMath.Format(totals.Rounding, 2),
                PricingMath.Format(totals.Payable, 2)));
    }
}
