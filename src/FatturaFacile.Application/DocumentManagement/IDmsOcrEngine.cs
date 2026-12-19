// <copyright file="IDmsOcrEngine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Reads the text of a file; a scanning engine can replace the built-in one.</summary>
public interface IDmsOcrEngine
{
    /// <summary>Reads a file.</summary>
    /// <param name="content">The plain content.</param>
    /// <param name="contentType">The content type of the file.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The text, or the reason the file could not be read.</returns>
    public Task<DmsOcrResult> ReadAsync(ReadOnlyMemory<byte> content, string contentType, CancellationToken cancellationToken);
}
