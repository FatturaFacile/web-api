// <copyright file="PosStockDemand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>The stock of one product that a sale can take from, with what is already planned to be taken.</summary>
/// <param name="quants">The quants with available stock, in the order they are taken.</param>
public sealed class PosStockDemand(IReadOnlyList<StockQuant> quants)
{
    private readonly Dictionary<Guid, decimal> _planned = [];

    /// <summary>Gets what is taken by quant.</summary>
    public IEnumerable<(StockQuant Quant, decimal Quantity)> Planned =>
        quants.Where(q => _planned.ContainsKey(q.Id)).Select(q => (q, _planned[q.Id]));

    /// <summary>Plans to take up to a quantity, from the preferred lot first.</summary>
    /// <param name="quantity">The quantity wanted.</param>
    /// <param name="lotId">The lot picked at the till.</param>
    /// <returns>The quantity found.</returns>
    public decimal Take(decimal quantity, Guid? lotId = null)
    {
        var remaining = quantity;
        foreach (var quant in quants.OrderBy(q => lotId is null || q.LotId != lotId))
        {
            var taken = Math.Min(remaining, quant.QuantityAvailable - _planned.GetValueOrDefault(quant.Id));
            if (taken > 0m)
            {
                _planned[quant.Id] = _planned.GetValueOrDefault(quant.Id) + taken;
                remaining -= taken;
            }
        }

        return quantity - remaining;
    }
}
