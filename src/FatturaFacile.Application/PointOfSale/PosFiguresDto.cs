// <copyright file="PosFiguresDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PointOfSale;

/// <summary>The totals of a shift, shared by the X and Z reports.</summary>
public record PosFiguresDto
{
    /// <summary>Gets the completed sales.</summary>
    public int OrdersCount { get; init; }

    /// <summary>Gets the invoiced sales.</summary>
    public int InvoicedOrdersCount { get; init; }

    /// <summary>Gets the parked carts.</summary>
    public int ParkedOrdersCount { get; init; }

    /// <summary>Gets the sales with VAT.</summary>
    public decimal GrossTotal { get; init; }

    /// <summary>Gets the sales without VAT.</summary>
    public decimal NetTotal { get; init; }

    /// <summary>Gets the VAT.</summary>
    public decimal VatTotal { get; init; }

    /// <summary>Gets the cash rounding.</summary>
    public decimal RoundingTotal { get; init; }

    /// <summary>Gets the takings by tender.</summary>
    public IReadOnlyList<PosTenderTotalDto> ByTender { get; init; } = [];

    /// <summary>Gets the totals by VAT rate.</summary>
    public IReadOnlyList<PosVatTotalDto> VatBreakdown { get; init; } = [];

    /// <summary>Gets the drawer.</summary>
    public PosCashSummaryDto Cash { get; init; } = new();
}
