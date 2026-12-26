// <copyright file="IBulkFileStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Stores the files of bulk operations.</summary>
public interface IBulkFileStore
{
    /// <summary>Saves a file.</summary>
    /// <param name="path">The relative path.</param>
    /// <param name="content">The content.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task SaveAsync(string path, ReadOnlyMemory<byte> content, CancellationToken cancellationToken);

    /// <summary>Reads a file.</summary>
    /// <param name="path">The relative path.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The content, or null when missing.</returns>
    public Task<byte[]?> ReadAsync(string path, CancellationToken cancellationToken);
}
