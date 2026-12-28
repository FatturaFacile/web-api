// <copyright file="PosCashSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PointOfSale;

/// <summary>The drawer of a shift. The counted figures exist only once the shift is closed, the expected cash never on a blind report.</summary>
public sealed record PosCashSummaryDto
{
    /// <summary>Gets the opening float.</summary>
    public decimal OpeningCashFloat { get; init; }

    /// <summary>Gets the cash taken for sales, net of change.</summary>
    public decimal CashSales { get; init; }

    /// <summary>Gets the cash put in.</summary>
    public decimal CashIn { get; init; }

    /// <summary>Gets the cash paid out.</summary>
    public decimal CashOut { get; init; }

    /// <summary>Gets the cash moved to the safe.</summary>
    public decimal SafeDrops { get; init; }

    /// <summary>Gets the cash handed back for returns.</summary>
    public decimal CashRefunds { get; init; }

    /// <summary>Gets the cash the drawer should hold.</summary>
    public decimal? ExpectedClosingCash { get; init; }

    /// <summary>Gets the counted cash.</summary>
    public decimal? CountedClosingCash { get; init; }

    /// <summary>Gets the counted minus the expected cash.</summary>
    public decimal? CashDifferenceAmount { get; init; }

    /// <summary>Gets the counted notes and coins.</summary>
    public IReadOnlyList<PosDenominationInput>? Denominations { get; init; }
}
