// <copyright file="MarginCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Controlling.Common;
using FatturaFacile.Domain.Controlling;

namespace FatturaFacile.Application.Controlling.Margins;

/// <summary>The figures of the margin reports.</summary>
public static class MarginCalculator
{
    private const string CreditNote = "credit_note";

    private static readonly (string Key, Func<MarginMetricsDto, decimal> Value)[] Compared =
    [
        ("net_revenue", m => m.NetRevenue),
        ("gross_margin", m => m.GrossMargin),
        ("commercial_margin", m => m.CommercialMargin),
        ("full_industrial_margin", m => m.FullIndustrialMargin),
        ("margin", m => m.Margin),
        ("direct_cogs", m => m.DirectCogs),
        ("allocated_overheads", m => m.AllocatedOverheads),
    ];

    /// <summary>Totals a group of facts.</summary>
    /// <param name="facts">The facts.</param>
    /// <param name="tier">The margin tier.</param>
    /// <returns>The figures.</returns>
    public static MarginMetricsDto Metrics(IReadOnlyCollection<SalesMarginFact> facts, string tier)
    {
        ArgumentNullException.ThrowIfNull(facts);
        var sales = facts.Where(f => !string.Equals(f.DocumentType, CreditNote, StringComparison.Ordinal)).ToList();
        var gross = ControllingMath.Amount(sales.Sum(f => f.GrossRevenue));
        var creditNotes = ControllingMath.Amount(-facts.Where(f => string.Equals(f.DocumentType, CreditNote, StringComparison.Ordinal)).Sum(f => f.NetRevenue));
        var net = ControllingMath.Amount(facts.Sum(f => f.NetRevenue));
        var quantity = ControllingMath.Amount(facts.Sum(f => f.QuantitySold));
        var cogs = ControllingMath.Amount(facts.Sum(f => f.DirectCogsAmount));
        var first = ControllingMath.Amount(facts.Sum(f => f.FirstContributionMargin));
        var second = ControllingMath.Amount(facts.Sum(f => f.SecondContributionMargin));
        var full = ControllingMath.Amount(facts.Sum(f => f.FullIndustrialMargin));
        var margin = tier switch
        {
            MarginContract.CommercialTier => second,
            MarginContract.FullTier => full,
            _ => first,
        };
        return new MarginMetricsDto
        {
            Quantity = quantity,
            GrossRevenue = gross,
            Discounts = ControllingMath.Amount(sales.Sum(f => f.DiscountAmount)),
            CreditNotes = creditNotes,
            NetRevenue = net,
            DirectCogs = cogs,
            AllocatedOverheads = ControllingMath.Amount(facts.Sum(f => f.AllocatedOverheadAmount)),
            Commissions = ControllingMath.Amount(facts.Sum(f => f.CommissionAmount)),
            Logistics = ControllingMath.Amount(facts.Sum(f => f.LogisticsCostAmount)),
            GrossMargin = first,
            GrossMarginPercent = ControllingMath.Percent(first, net),
            CommercialMargin = second,
            FullIndustrialMargin = full,
            Margin = margin,
            MarginPercent = ControllingMath.Percent(margin, net),
            CreditNoteIncidencePercent = ControllingMath.Percent(creditNotes, gross),
            AverageSellingPrice = ControllingMath.Amount(ControllingMath.Divide(net, quantity)),
            UnitCost = ControllingMath.Amount(ControllingMath.Divide(cogs, quantity)),
            UnitMargin = ControllingMath.Amount(ControllingMath.Divide(first, quantity)),
        };
    }

    /// <summary>Compares two sets of figures.</summary>
    /// <param name="current">The figures of the period.</param>
    /// <param name="baseline">The figures compared with.</param>
    /// <returns>The differences by figure name.</returns>
    public static IReadOnlyDictionary<string, MarginDeltaDto> Deltas(MarginMetricsDto current, MarginMetricsDto baseline)
    {
        ArgumentNullException.ThrowIfNull(current);
        ArgumentNullException.ThrowIfNull(baseline);
        var deltas = Compared.ToDictionary(
            c => c.Key,
            c =>
            {
                var delta = c.Value(current) - c.Value(baseline);
                return new MarginDeltaDto(delta, ControllingMath.Percent(delta, Math.Abs(c.Value(baseline))));
            },
            StringComparer.Ordinal);
        deltas["margin_percent"] = new MarginDeltaDto(current.MarginPercent - baseline.MarginPercent, 0m);
        return deltas;
    }

    /// <summary>Gives the figure the explorer sorts by; an unknown name sorts everything alike.</summary>
    /// <param name="metrics">The figures.</param>
    /// <param name="name">The figure name.</param>
    /// <returns>The figure.</returns>
    public static decimal SortValue(MarginMetricsDto metrics, string name)
    {
        ArgumentNullException.ThrowIfNull(metrics);
        return name switch
        {
            "quantity" => metrics.Quantity,
            "gross_revenue" => metrics.GrossRevenue,
            "discounts" => metrics.Discounts,
            "credit_notes" => metrics.CreditNotes,
            "net_revenue" => metrics.NetRevenue,
            "direct_cogs" => metrics.DirectCogs,
            "allocated_overheads" => metrics.AllocatedOverheads,
            "commissions" => metrics.Commissions,
            "logistics" => metrics.Logistics,
            "gross_margin" => metrics.GrossMargin,
            "gross_margin_percent" => metrics.GrossMarginPercent,
            "commercial_margin" => metrics.CommercialMargin,
            "full_industrial_margin" => metrics.FullIndustrialMargin,
            "margin" => metrics.Margin,
            "margin_percent" => metrics.MarginPercent,
            "credit_note_incidence_percent" => metrics.CreditNoteIncidencePercent,
            "average_selling_price" => metrics.AverageSellingPrice,
            "unit_cost" => metrics.UnitCost,
            "unit_margin" => metrics.UnitMargin,
            _ => 0m,
        };
    }
}
