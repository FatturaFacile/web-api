// <copyright file="PreservationPackageSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Tells the preservation chain of the document manager which packages of the archive were closed; a disposed package stays in the chain.</summary>
/// <param name="packages">The packages.</param>
public sealed class PreservationPackageSource(IRepository<PreservationPackage> packages) : IDmsPreservationPackageSource
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<DmsClosedPackage>> ListClosedAsync(CancellationToken cancellationToken) => ListClosedCoreAsync(cancellationToken);

    private async Task<IReadOnlyList<DmsClosedPackage>> ListClosedCoreAsync(CancellationToken cancellationToken)
    {
        var rows = await packages.ListAsync(p => p.PackageHash != null && p.ClosedAt != null, cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(p => new DmsClosedPackage(p.Id, p.PackageHash!, p.ClosedAt!.Value))];
    }
}
