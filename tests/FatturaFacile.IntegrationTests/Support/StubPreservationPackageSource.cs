// <copyright file="StubPreservationPackageSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DocumentManagement;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>A preservation module that reports the closed packages it is given.</summary>
public sealed class StubPreservationPackageSource : IDmsPreservationPackageSource
{
    /// <summary>Gets the closed packages the stub reports.</summary>
    public IList<DmsClosedPackage> Packages { get; } = [];

    /// <inheritdoc/>
    public Task<IReadOnlyList<DmsClosedPackage>> ListClosedAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<DmsClosedPackage>>([.. Packages]);
}
