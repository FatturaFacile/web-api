// <copyright file="QuotePricing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quoting.Snapshots;

/// <summary>
/// The result of pricing a quote for a selection of the customer.
/// </summary>
/// <param name="Lines">The price of each line.</param>
/// <param name="SectionSubtotals">The net subtotal of each section.</param>
/// <param name="TaxBreakdown">The net and the tax by VAT rate.</param>
/// <param name="Totals">The totals.</param>
public sealed record QuotePricing(
    IReadOnlyDictionary<Guid, QuoteLinePricing> Lines,
    IReadOnlyDictionary<Guid, decimal> SectionSubtotals,
    IReadOnlyList<QuoteTaxBreakdown> TaxBreakdown,
    QuoteTotals Totals);
