// <copyright file="PickStockHold.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Picking;

/// <summary>
/// Gives back what a pick line holds: takes the units of the line off the reservation count of its quant.
/// </summary>
/// <param name="quants">The stock quants.</param>
public sealed class PickStockHold(IRepository<StockQuant> quants)
{
    /// <summary>
    /// Frees the hold of a line.
    /// </summary>
    /// <param name="line">The line.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The quant of the line, with its reservation count reduced.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.BusinessRuleViolationException">The stock of the line is not in its bin any more.</exception>
    public Task<StockQuant> FreeAsync(StockPickLine line, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(line);
        return FreeCoreAsync(line, cancellationToken);
    }

    private async Task<StockQuant> FreeCoreAsync(StockPickLine line, CancellationToken cancellationToken)
    {
        var binId = line.WarehouseBinId;
        var itemId = line.StockItemId;
        var lotId = line.LotId;
        var found = await quants.ListAsync(q => q.WarehouseBinId == binId && q.StockItemId == itemId && q.LotId == lotId, cancellationToken).ConfigureAwait(false);
        var quantId = (found.OrderBy(q => q.Id).FirstOrDefault() ?? throw InventoryErrors.PickStockGone()).Id;
        var quant = await quants.GetByIdAsync(quantId, cancellationToken).ConfigureAwait(false) ?? throw InventoryErrors.PickStockGone();
        quant.SetReserved(Math.Max(0m, InventoryMath.Quantity(quant.QuantityReserved - line.QuantityToPick)));
        quants.Update(quant);
        return quant;
    }
}
