// <copyright file="IQuoteDocumentStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quoting.Documents;

/// <summary>
/// The storage of the signed proposals and the audit certificates of the quotes (the "quoting.storage_disk" of Laravel).
/// </summary>
public interface IQuoteDocumentStore
{
    /// <summary>
    /// Stores a document, replacing the one at the same path.
    /// </summary>
    /// <param name="path">The path inside the storage.</param>
    /// <param name="content">The bytes.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the document is stored.</returns>
    public Task SaveAsync(string path, byte[] content, CancellationToken cancellationToken);

    /// <summary>
    /// Reads a document.
    /// </summary>
    /// <param name="path">The path inside the storage.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bytes, or <see langword="null"/> when no document is stored at the path.</returns>
    public Task<byte[]?> ReadAsync(string path, CancellationToken cancellationToken);
}
