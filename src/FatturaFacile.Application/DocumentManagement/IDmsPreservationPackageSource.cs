// <copyright file="IDmsPreservationPackageSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Tells which preservation packages of the company are closed; the preservation modules register one.</summary>
public interface IDmsPreservationPackageSource
{
    /// <summary>Lists the closed packages of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The closed packages.</returns>
    public Task<IReadOnlyList<DmsClosedPackage>> ListClosedAsync(CancellationToken cancellationToken);
}
