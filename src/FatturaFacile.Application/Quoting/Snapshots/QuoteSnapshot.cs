// <copyright file="QuoteSnapshot.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quoting.Snapshots;

/// <summary>
/// The content of a quote revision at a moment: what the customer is offered, frozen when the revision is sent.
/// </summary>
/// <param name="Header">The header.</param>
/// <param name="Sections">The sections, in order.</param>
/// <param name="Lines">The lines, in order.</param>
/// <param name="Totals">The totals with every optional line at its default selection.</param>
/// <param name="TaxBreakdown">The net and the tax by VAT rate.</param>
public sealed record QuoteSnapshot(
    QuoteSnapshotHeader Header,
    IReadOnlyList<QuoteSnapshotSection> Sections,
    IReadOnlyList<QuoteSnapshotLine> Lines,
    QuoteTotals Totals,
    IReadOnlyList<QuoteTaxBreakdown> TaxBreakdown);
