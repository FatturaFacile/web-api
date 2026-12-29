// <copyright file="ICertifiedMailFileStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// Private storage of the preserved envelopes and attachments.
/// </summary>
public interface ICertifiedMailFileStore
{
    /// <summary>Writes a file.</summary>
    /// <param name="path">Relative path.</param>
    /// <param name="content">The bytes.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task SaveAsync(string path, ReadOnlyMemory<byte> content, CancellationToken cancellationToken);

    /// <summary>Reads a file.</summary>
    /// <param name="path">Relative path.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bytes, or null.</returns>
    public Task<byte[]?> ReadAsync(string path, CancellationToken cancellationToken);
}
