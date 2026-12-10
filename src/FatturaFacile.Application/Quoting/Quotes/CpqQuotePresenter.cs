// <copyright file="CpqQuotePresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Pricing.Resolution;
using FatturaFacile.Domain.Quoting;

namespace FatturaFacile.Application.Quoting.Quotes;

/// <summary>
/// Builds the <see cref="CpqQuoteDto"/> of a quote revision.
/// </summary>
public static class CpqQuotePresenter
{
    /// <summary>
    /// Presents a revision without its relations (the list).
    /// </summary>
    /// <param name="quote">The revision.</param>
    /// <returns>The DTO.</returns>
    public static CpqQuoteDto Present(CpqQuote quote)
    {
        ArgumentNullException.ThrowIfNull(quote);
        return new CpqQuoteDto(
            quote.Id,
            quote.RootQuoteId,
            quote.ParentQuoteId,
            quote.QuoteNumber,
            quote.Revision,
            quote.Status,
            quote.Jurisdiction,
            quote.Locale,
            quote.ContactId,
            quote.CustomerName,
            quote.CustomerEmail,
            quote.Currency,
            quote.ValidUntil?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            quote.PaymentTerms,
            quote.Incoterms,
            quote.CoverLetter,
            quote.TermsAndConditions,
            PricingMath.Format(quote.HeaderDiscountPercent, 4),
            PricingMath.Format(quote.MinMarginPercent, 4),
            quote.RequiresApproval,
            quote.AutoConvert,
            quote.AutoConvertTarget,
            quote.SignatureLevel,
            new CpqQuoteTotalsDto(
                PricingMath.Format(quote.TotalNet, 2),
                PricingMath.Format(quote.TotalTax, 2),
                PricingMath.Format(quote.TotalGross, 2),
                PricingMath.Format(quote.TotalCost, 2),
                PricingMath.Format(quote.MarginPercent, 2)),
            quote.SnapshotHash,
            quote.IssuedAt,
            quote.AcceptedAt,
            quote.SignedDocumentHash,
            quote.AuditCertificateHash,
            quote.ConvertedSalesOrderId);
    }

    /// <summary>
    /// Presents a revision with its sections and lines (the draft written by a create or an update).
    /// </summary>
    /// <param name="quote">The revision.</param>
    /// <param name="sections">The sections.</param>
    /// <param name="lines">The lines.</param>
    /// <returns>The DTO.</returns>
    public static CpqQuoteDto Present(CpqQuote quote, IReadOnlyList<CpqQuoteSection> sections, IReadOnlyList<CpqQuoteLine> lines)
    {
        ArgumentNullException.ThrowIfNull(sections);
        ArgumentNullException.ThrowIfNull(lines);
        return Present(quote) with { Sections = ToDtos(sections), Lines = ToDtos(lines) };
    }

    /// <summary>
    /// Presents a revision with everything attached to it (the detail).
    /// </summary>
    /// <param name="quote">The revision.</param>
    /// <param name="sections">The sections.</param>
    /// <param name="lines">The lines.</param>
    /// <param name="events">The audit events.</param>
    /// <param name="envelopes">The signature envelopes.</param>
    /// <param name="comments">The comments.</param>
    /// <returns>The DTO.</returns>
    public static CpqQuoteDto Present(
        CpqQuote quote,
        IReadOnlyList<CpqQuoteSection> sections,
        IReadOnlyList<CpqQuoteLine> lines,
        IReadOnlyList<CpqAuditEvent> events,
        IReadOnlyList<CpqSignatureEnvelope> envelopes,
        IReadOnlyList<CpqComment> comments)
    {
        ArgumentNullException.ThrowIfNull(events);
        ArgumentNullException.ThrowIfNull(envelopes);
        ArgumentNullException.ThrowIfNull(comments);
        var detailed = Present(quote, sections, lines);
        return detailed with
        {
            AuditEvents = ToDtos(events),
            SignatureEnvelopes = ToDtos(envelopes),
            Comments = ToDtos(comments),
        };
    }

    private static List<CpqAuditEventDto> ToDtos(IEnumerable<CpqAuditEvent> rows) =>
        [.. rows.OrderBy(e => e.Sequence).Select(e => new CpqAuditEventDto(e.Sequence, e.EventName, e.Actor, e.IpAddress, e.OccurredAt, e.EventHash))];

    private static List<CpqSignatureEnvelopeDto> ToDtos(IEnumerable<CpqSignatureEnvelope> rows) =>
        [.. rows.OrderBy(e => e.CreatedAt).Select(e => new CpqSignatureEnvelopeDto(e.Id, e.Level, e.Provider, e.Status, e.SignerName, e.SignedAt, e.DocumentHash))];

    private static List<CpqCommentDto> ToDtos(IEnumerable<CpqComment> rows) =>
        [.. rows.OrderBy(c => c.CreatedAt).Select(c => new CpqCommentDto(c.AuthorType, c.AuthorName, c.Body, c.CreatedAt))];

    private static List<CpqSectionDto> ToDtos(IEnumerable<CpqQuoteSection> rows) =>
        [.. rows.OrderBy(s => s.SortOrder).Select(s => new CpqSectionDto(s.Id, s.Title, s.Description, s.PageBreakBefore, PricingMath.Format(s.DiscountPercent, 4), s.SortOrder))];

    private static List<CpqLineDto> ToDtos(IEnumerable<CpqQuoteLine> rows) =>
        [.. rows.OrderBy(l => l.SortOrder).Select(ToDto)];

    private static CpqLineDto ToDto(CpqQuoteLine l) =>
        new(
            l.Id,
            l.SectionId,
            l.LineType,
            l.SelectionMode,
            l.AlternativeGroup,
            l.IsDefaultSelected,
            l.Sku,
            l.Description,
            l.Uom,
            PricingMath.Format(l.Quantity, 4),
            PricingMath.Format(l.UnitPrice, 4),
            PricingMath.Format(l.UnitCost, 4),
            PricingMath.Format(l.DiscountPercent, 4),
            PricingMath.Format(l.DiscountFixed, 4),
            Tiers(l.TierPrices),
            PricingMath.Format(l.TaxRate, 4),
            l.SortOrder);

    private static JsonElement? Tiers(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }
}
