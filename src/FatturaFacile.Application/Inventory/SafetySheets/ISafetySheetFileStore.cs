// <copyright file="ISafetySheetFileStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.SafetySheets;

/// <summary>
/// Stores the files of the safety data sheets (the legacy private disk).
/// </summary>
public interface ISafetySheetFileStore
{
    /// <summary>
    /// Saves a file.
    /// </summary>
    /// <param name="path">The relative storage path.</param>
    /// <param name="content">The content.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the file is stored.</returns>
    public Task SaveAsync(string path, ReadOnlyMemory<byte> content, CancellationToken cancellationToken);

    /// <summary>
    /// Reads a file.
    /// </summary>
    /// <param name="path">The relative storage path.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The content, or <see langword="null"/> when the file does not exist.</returns>
    public Task<byte[]?> ReadAsync(string path, CancellationToken cancellationToken);
}
