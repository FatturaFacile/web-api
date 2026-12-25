// <copyright file="IntercompanyPackageAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Reads a package of the active tenant and checks that the user can reach every entity of the group of its run.
/// </summary>
/// <param name="packages">The packages.</param>
/// <param name="access">The run access.</param>
public sealed class IntercompanyPackageAccess(IRepository<IntercompanyConsolidationPackage> packages, IntercompanyRunAccess access)
{
    /// <summary>Reads a readable package.</summary>
    /// <param name="id">The package.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The readable package.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">When there is no such package.</exception>
    public async Task<IntercompanyConsolidationPackage> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var package = await packages.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw IntercompanyErrors.Missing();
        _ = await access.GetAsync(package.RunId, cancellationToken).ConfigureAwait(false);
        return package;
    }
}
