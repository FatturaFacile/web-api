// <copyright file="IRmaPhotoStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.RmaEngine.Photos;

/// <summary>
/// Stores the evidence photos of the returns (the legacy private disk, folder "rma/{tenant}").
/// </summary>
public interface IRmaPhotoStore
{
    /// <summary>
    /// Saves a photo.
    /// </summary>
    /// <param name="path">The relative storage path.</param>
    /// <param name="content">The content.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the photo is stored.</returns>
    public Task SaveAsync(string path, ReadOnlyMemory<byte> content, CancellationToken cancellationToken);

    /// <summary>
    /// Reads a photo.
    /// </summary>
    /// <param name="path">The relative storage path.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The content, or <see langword="null"/> when the photo does not exist.</returns>
    public Task<byte[]?> ReadAsync(string path, CancellationToken cancellationToken);
}
