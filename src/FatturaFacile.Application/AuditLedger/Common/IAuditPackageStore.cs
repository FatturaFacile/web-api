// <copyright file="IAuditPackageStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AuditLedger.Common;

/// <summary>
/// Stores the signed export packages of the audit ledger.
/// </summary>
public interface IAuditPackageStore
{
    /// <summary>
    /// Stores a package.
    /// </summary>
    /// <param name="path">The relative path.</param>
    /// <param name="content">The zip package.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the package is stored.</returns>
    public Task SaveAsync(string path, byte[] content, CancellationToken cancellationToken);

    /// <summary>
    /// Reads a package.
    /// </summary>
    /// <param name="path">The relative path.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The package, or <see langword="null"/> when it is no longer stored.</returns>
    public Task<byte[]?> ReadAsync(string path, CancellationToken cancellationToken);
}
