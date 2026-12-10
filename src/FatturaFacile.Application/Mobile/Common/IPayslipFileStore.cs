// <copyright file="IPayslipFileStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Mobile.Common;

/// <summary>
/// Keeps the PDF files of the documents published to the employees (Laravel private "local" disk).
/// </summary>
public interface IPayslipFileStore
{
    /// <summary>Stores a file.</summary>
    /// <param name="path">The relative path of the file.</param>
    /// <param name="content">The content.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the file is stored.</returns>
    public Task SaveAsync(string path, ReadOnlyMemory<byte> content, CancellationToken cancellationToken);

    /// <summary>Reads a file.</summary>
    /// <param name="path">The relative path of the file.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The content, or <see langword="null"/> when the file does not exist.</returns>
    public Task<byte[]?> ReadAsync(string path, CancellationToken cancellationToken);
}
