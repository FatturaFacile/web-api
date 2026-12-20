// <copyright file="IPrintAssetStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Reads the pictures of the letterhead of a company (the logos) from the file store.</summary>
public interface IPrintAssetStore
{
    /// <summary>Reads a picture.</summary>
    /// <param name="tenantId">The company that owns the picture.</param>
    /// <param name="path">The relative path stored in the letterhead profile.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bytes, or <see langword="null"/> when the picture does not exist or is not readable.</returns>
    public Task<byte[]?> ReadAsync(Guid tenantId, string path, CancellationToken cancellationToken);
}
