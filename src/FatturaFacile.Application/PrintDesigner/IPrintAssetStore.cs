// <copyright file="IPrintAssetStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Reads, writes and lists the pictures of the letterhead of a company (the logos) in the file store.</summary>
public interface IPrintAssetStore
{
    /// <summary>Reads a picture.</summary>
    /// <param name="tenantId">The company that owns the picture.</param>
    /// <param name="path">The relative path stored in the letterhead profile.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bytes, or <see langword="null"/> when the picture does not exist or is not readable.</returns>
    public Task<byte[]?> ReadAsync(Guid tenantId, string path, CancellationToken cancellationToken);

    /// <summary>Stores a picture, replacing a file of the same path.</summary>
    /// <param name="tenantId">The company that owns the picture.</param>
    /// <param name="path">The relative path (logos/name.png); a path that leaves the directory of the company is refused.</param>
    /// <param name="content">The bytes of the file.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the file is written.</returns>
    public Task WriteAsync(Guid tenantId, string path, byte[] content, CancellationToken cancellationToken);

    /// <summary>Deletes a picture.</summary>
    /// <param name="tenantId">The company that owns the picture.</param>
    /// <param name="path">The relative path.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the file existed and was deleted.</returns>
    public Task<bool> DeleteAsync(Guid tenantId, string path, CancellationToken cancellationToken);

    /// <summary>Lists the pictures of a folder of the company.</summary>
    /// <param name="tenantId">The company that owns the pictures.</param>
    /// <param name="folder">The folder relative to the directory of the company (logos).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The files of the folder, empty when it does not exist.</returns>
    public Task<IReadOnlyList<PrintAssetInfo>> ListAsync(Guid tenantId, string folder, CancellationToken cancellationToken);
}
