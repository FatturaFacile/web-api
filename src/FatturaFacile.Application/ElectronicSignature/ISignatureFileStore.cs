// <copyright file="ISignatureFileStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Keeps the documents of the signature envelopes (original, working copy, signed document). Nothing here is publicly addressable.</summary>
public interface ISignatureFileStore
{
    /// <summary>Saves a file.</summary>
    /// <param name="path">The relative storage path.</param>
    /// <param name="content">The content.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task SaveAsync(string path, ReadOnlyMemory<byte> content, CancellationToken cancellationToken);

    /// <summary>Reads a file.</summary>
    /// <param name="path">The relative storage path.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The content, or <see langword="null"/> when the file does not exist.</returns>
    public Task<byte[]?> ReadAsync(string path, CancellationToken cancellationToken);

    /// <summary>Removes a file, if it exists.</summary>
    /// <param name="path">The relative storage path.</param>
    /// <returns>A task.</returns>
    public Task DeleteAsync(string path);
}
