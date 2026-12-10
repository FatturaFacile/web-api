// <copyright file="IBackupFileStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TenantBackups;

/// <summary>
/// Keeps the backup archives (Laravel private "backup.disk").
/// </summary>
public interface IBackupFileStore
{
    /// <summary>Stores an archive, replacing a file with the same path.</summary>
    /// <param name="path">The relative path of the archive.</param>
    /// <param name="content">The content.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the archive is stored.</returns>
    public Task SaveAsync(string path, ReadOnlyMemory<byte> content, CancellationToken cancellationToken);

    /// <summary>Reads an archive.</summary>
    /// <param name="path">The relative path of the archive.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The content, or <see langword="null"/> when the archive does not exist.</returns>
    public Task<byte[]?> ReadAsync(string path, CancellationToken cancellationToken);

    /// <summary>Removes an archive; a missing archive is not an error.</summary>
    /// <param name="path">The relative path of the archive.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the archive is gone.</returns>
    public Task DeleteAsync(string path, CancellationToken cancellationToken);
}
