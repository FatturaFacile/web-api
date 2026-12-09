// <copyright file="IPpeUsageChecker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AdventureParks.Ppe;

/// <summary>
/// Tells whether an item is still out on a ticket.
/// </summary>
public interface IPpeUsageChecker
{
    /// <summary>Tells whether an assignment of the item has not been returned.</summary>
    /// <param name="ppeAssetId">The item.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the item is out.</returns>
    public Task<bool> IsOutAsync(Guid ppeAssetId, CancellationToken cancellationToken);
}
