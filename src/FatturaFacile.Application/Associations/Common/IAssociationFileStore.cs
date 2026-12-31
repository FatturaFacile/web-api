// <copyright file="IAssociationFileStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Common;

/// <summary>Stores the private files of the associations module.</summary>
public interface IAssociationFileStore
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
    /// <returns>The content, <see langword="null"/> when the file does not exist.</returns>
    public Task<byte[]?> ReadAsync(string path, CancellationToken cancellationToken);

    /// <summary>Deletes a file; a missing file is ignored.</summary>
    /// <param name="path">The relative storage path.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the file is gone.</returns>
    public Task DeleteAsync(string path, CancellationToken cancellationToken);
}
