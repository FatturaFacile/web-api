// <copyright file="IDataExportFileStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DataExport;

/// <summary>Keeps the files of the data exports.</summary>
public interface IDataExportFileStore
{
    /// <summary>Saves a file.</summary>
    /// <param name="path">The relative storage path.</param>
    /// <param name="content">The content.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the file is stored.</returns>
    public Task SaveAsync(string path, ReadOnlyMemory<byte> content, CancellationToken cancellationToken);

    /// <summary>Reads a file.</summary>
    /// <param name="path">The relative storage path.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The content, or null when the file does not exist.</returns>
    public Task<byte[]?> ReadAsync(string path, CancellationToken cancellationToken);

    /// <summary>Removes a file, if it exists.</summary>
    /// <param name="path">The relative storage path.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the file is removed.</returns>
    public Task DeleteAsync(string path, CancellationToken cancellationToken);
}
