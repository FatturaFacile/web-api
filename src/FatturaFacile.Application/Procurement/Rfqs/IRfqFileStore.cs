// <copyright file="IRfqFileStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Stores the files of the RFQs: the technical attachments and the quote files of the suppliers (Laravel "local" disk).
/// </summary>
public interface IRfqFileStore
{
    /// <summary>
    /// Saves a file.
    /// </summary>
    /// <param name="path">The relative storage path.</param>
    /// <param name="content">The content.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the file is stored.</returns>
    public Task SaveAsync(string path, byte[] content, CancellationToken cancellationToken);

    /// <summary>
    /// Reads a file.
    /// </summary>
    /// <param name="path">The relative storage path.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The content, or <see langword="null"/> when the file does not exist.</returns>
    public Task<byte[]?> ReadAsync(string path, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes a file (nothing happens when it does not exist).
    /// </summary>
    /// <param name="path">The relative storage path.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the file is gone.</returns>
    public Task DeleteAsync(string path, CancellationToken cancellationToken);
}
