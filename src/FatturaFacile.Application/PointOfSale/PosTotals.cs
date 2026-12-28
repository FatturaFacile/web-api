// <copyright file="PosTotals.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PointOfSale;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>
/// The arithmetic of the till: per line net = quantity x unit price x (1 - discount), rounded to 2 decimals, VAT per line rounded
/// to 2 decimals, so the receipt and the ledger always agree.
/// </summary>
public static class PosTotals
{
    /// <summary>Rounds an amount to cents, halves away from zero.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The rounded value.</returns>
    public static decimal Money(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    /// <summary>Computes the amounts of a line.</summary>
    /// <param name="quantity">The quantity.</param>
    /// <param name="unitPriceNet">The unit price.</param>
    /// <param name="discountPercent">The discount.</param>
    /// <param name="vatRate">The VAT rate.</param>
    /// <returns>The amounts.</returns>
    public static PosLineAmounts Line(decimal quantity, decimal unitPriceNet, decimal discountPercent, decimal vatRate)
    {
        var net = Money(quantity * unitPriceNet * (1m - (discountPercent / 100m)));
        var vat = Money(net * vatRate / 100m);
        return new PosLineAmounts(net, vat, net + vat);
    }

    /// <summary>Groups lines by VAT rate.</summary>
    /// <param name="lines">The lines.</param>
    /// <returns>The totals by rate, lowest first.</returns>
    public static IReadOnlyList<PosVatTotalDto> ByRate(IEnumerable<PosOrderLine> lines) =>
    [
        .. lines.GroupBy(l => l.VatRate)
            .OrderBy(g => g.Key)
            .Select(g => new PosVatTotalDto(g.Key, g.Sum(l => l.NetAmount), g.Sum(l => l.VatAmount), g.Sum(l => l.LineTotalGross))),
    ];
}
