// <copyright file="RetailReturnAmounts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.PointOfSale;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>The value of a returned part of a sale line.</summary>
public static class RetailReturnAmounts
{
    /// <summary>
    /// Gets the line of the return. The last part of a line takes what is left of it, so that the returns of a line add up
    /// to the cent.
    /// </summary>
    /// <param name="sold">The line of the sale.</param>
    /// <param name="quantity">The quantity given back now, above zero and at most what is open.</param>
    /// <param name="earlier">The returns of this line so far.</param>
    /// <returns>The return line, not yet tied to a return.</returns>
    public static RetailReturnLine Of(PosOrderLine sold, decimal quantity, IReadOnlyList<RetailReturnLine> earlier)
    {
        ArgumentNullException.ThrowIfNull(sold);
        ArgumentNullException.ThrowIfNull(earlier);
        var last = quantity == sold.Quantity - earlier.Sum(l => l.Quantity);
        var net = last
            ? sold.NetAmount - earlier.Sum(l => l.NetAmount)
            : Math.Round(sold.NetAmount * quantity / sold.Quantity, 2, MidpointRounding.AwayFromZero);
        var tax = last
            ? sold.VatAmount - earlier.Sum(l => l.TaxAmount)
            : Math.Round(sold.VatAmount * quantity / sold.Quantity, 2, MidpointRounding.AwayFromZero);
        return new RetailReturnLine
        {
            PosSaleItemId = sold.Id,
            ProductId = sold.ProductId,
            Description = sold.Description,
            Quantity = quantity,
            TaxRate = sold.VatRate,
            NetAmount = net,
            TaxAmount = tax,
            GrossAmount = net + tax,
        };
    }
}
