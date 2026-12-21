// <copyright file="IRawMaterialStockPort.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArtisanalGelato.Services;

/// <summary>
/// Port for deducting raw materials consumed by a gelato lot from inventory stock.
/// </summary>
public interface IRawMaterialStockPort
{
    /// <summary>
    /// Issues the specified quantity of a stock item for a gelato lot.
    /// </summary>
    /// <param name="stockItemId">The inventory stock item identifier.</param>
    /// <param name="quantity">The quantity in stock units to deduct.</param>
    /// <param name="stockLotNumber">The optional raw supplier lot number.</param>
    /// <param name="gelatoLotId">The consuming gelato lot identifier.</param>
    /// <param name="userId">The operator user identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public Task IssueAsync(
        Guid stockItemId,
        decimal quantity,
        string? stockLotNumber,
        Guid gelatoLotId,
        Guid? userId,
        CancellationToken cancellationToken);
}
