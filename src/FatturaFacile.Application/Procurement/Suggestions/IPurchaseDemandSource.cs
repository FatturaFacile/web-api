// <copyright file="IPurchaseDemandSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Suggestions;

/// <summary>
/// Tells which items have to be bought. Laravel reads the stock reorder rules (available stock plus quantity on order against
/// the reorder point, optionally net of the forecast demand) and the planned "buy" orders of the MRP; the inventory and the
/// manufacturing modules are not ported yet, so the default is <see cref="NoPurchaseDemandSource"/> and the module that owns
/// the stock replaces it.
/// </summary>
public interface IPurchaseDemandSource
{
    /// <summary>
    /// Lists the quantities to buy today.
    /// </summary>
    /// <param name="today">Today, in the time zone of the tenant.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The demand.</returns>
    public Task<IReadOnlyList<PurchaseDemand>> ListAsync(DateOnly today, CancellationToken cancellationToken);
}
