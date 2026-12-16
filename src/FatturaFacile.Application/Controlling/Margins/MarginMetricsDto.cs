// <copyright file="MarginMetricsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Controlling.Margins;

/// <summary>The margin waterfall of a group of sales facts: amounts at four places, percentages at two.</summary>
public sealed record MarginMetricsDto
{
    /// <summary>Gets the quantity sold.</summary>
    public decimal Quantity { get; init; }

    /// <summary>Gets the gross revenue, credit notes excluded.</summary>
    public decimal GrossRevenue { get; init; }

    /// <summary>Gets the discounts, credit notes excluded.</summary>
    public decimal Discounts { get; init; }

    /// <summary>Gets the credit notes.</summary>
    public decimal CreditNotes { get; init; }

    /// <summary>Gets the net revenue.</summary>
    public decimal NetRevenue { get; init; }

    /// <summary>Gets the direct cost of goods sold.</summary>
    public decimal DirectCogs { get; init; }

    /// <summary>Gets the allocated overheads.</summary>
    public decimal AllocatedOverheads { get; init; }

    /// <summary>Gets the commissions.</summary>
    public decimal Commissions { get; init; }

    /// <summary>Gets the logistics costs.</summary>
    public decimal Logistics { get; init; }

    /// <summary>Gets the first contribution margin.</summary>
    public decimal GrossMargin { get; init; }

    /// <summary>Gets the first contribution margin over the net revenue.</summary>
    public decimal GrossMarginPercent { get; init; }

    /// <summary>Gets the margin after commissions and logistics.</summary>
    public decimal CommercialMargin { get; init; }

    /// <summary>Gets the margin after the allocated overheads.</summary>
    public decimal FullIndustrialMargin { get; init; }

    /// <summary>Gets the margin of the selected tier.</summary>
    public decimal Margin { get; init; }

    /// <summary>Gets the margin of the selected tier over the net revenue.</summary>
    public decimal MarginPercent { get; init; }

    /// <summary>Gets the credit notes over the gross revenue.</summary>
    public decimal CreditNoteIncidencePercent { get; init; }

    /// <summary>Gets the net revenue per unit.</summary>
    public decimal AverageSellingPrice { get; init; }

    /// <summary>Gets the direct cost per unit.</summary>
    public decimal UnitCost { get; init; }

    /// <summary>Gets the first contribution margin per unit.</summary>
    public decimal UnitMargin { get; init; }
}
