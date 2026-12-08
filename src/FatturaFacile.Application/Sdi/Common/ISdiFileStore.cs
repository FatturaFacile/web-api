// <copyright file="ISdiFileStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sdi.Common;

/// <summary>
/// Keeps the XML files of the envelopes and of the receipts.
/// </summary>
public interface ISdiFileStore
{
    /// <summary>
    /// Stores a text file.
    /// </summary>
    /// <param name="path">The relative path.</param>
    /// <param name="content">The content.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task completing when the file is written.</returns>
    public Task SaveAsync(string path, string content, CancellationToken cancellationToken);

    /// <summary>
    /// Reads a text file.
    /// </summary>
    /// <param name="path">The relative path.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The content, or <see langword="null"/> when the file does not exist.</returns>
    public Task<string?> ReadAsync(string path, CancellationToken cancellationToken);
}
