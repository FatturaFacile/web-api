// <copyright file="RollupVersionStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ManufacturingCosting.Common;
using FatturaFacile.Domain.ManufacturingCosting;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ManufacturingCosting.Versions;

/// <summary>The stored versions of the tenant.</summary>
/// <param name="versions">The versions.</param>
public sealed class RollupVersionStore(IRepository<StandardCostRollupVersion> versions)
{
    /// <summary>Finds a version.</summary>
    /// <param name="id">The version.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored version.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">There is none.</exception>
    public async Task<StandardCostRollupVersion> FindAsync(Guid id, CancellationToken cancellationToken) =>
        await versions.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw CostingErrors.VersionNotFound();

    /// <summary>Tells whether a version has the code.</summary>
    /// <param name="code">The code.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True when taken.</returns>
    public Task<bool> CodeTakenAsync(string code, CancellationToken cancellationToken) =>
        versions.AnyAsync(v => v.Code == code, cancellationToken);
}
