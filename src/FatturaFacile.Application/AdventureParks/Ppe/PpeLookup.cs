// <copyright file="PpeLookup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AdventureParks.Common;
using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AdventureParks.Ppe;

/// <summary>
/// Finds items of the register.
/// </summary>
/// <param name="assets">The items.</param>
public sealed class PpeLookup(IRepository<PpeAsset> assets)
{
    /// <summary>Gets an item of the active tenant.</summary>
    /// <param name="id">The item.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked item.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">There is no such item.</exception>
    public async Task<PpeAsset> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await assets.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw AdventureParksErrors.Ppe();
}
