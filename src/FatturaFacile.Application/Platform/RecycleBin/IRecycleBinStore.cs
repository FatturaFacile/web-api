// <copyright file="IRecycleBinStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;

namespace FatturaFacile.Application.Platform.RecycleBin;

/// <summary>
/// The soft-deleted records of the active company, for the types of <see cref="RecycleBinCatalog"/>.
/// </summary>
public interface IRecycleBinStore
{
    /// <summary>Counts the deleted records.</summary>
    /// <param name="type">The type.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The count.</returns>
    public Task<int> CountAsync(string type, CancellationToken cancellationToken);

    /// <summary>Reads one page, most recently deleted first.</summary>
    /// <param name="type">The type.</param>
    /// <param name="page">The page, from one.</param>
    /// <param name="perPage">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page.</returns>
    public Task<GridPagedResult<RecycleBinEntry>> PageAsync(string type, int page, int perPage, CancellationToken cancellationToken);

    /// <summary>Finds a deleted record.</summary>
    /// <param name="type">The type.</param>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The record, or null when the company has no such deleted record.</returns>
    public Task<RecycleBinEntry?> FindAsync(string type, Guid id, CancellationToken cancellationToken);

    /// <summary>Restores a deleted record and saves the pending changes.</summary>
    /// <param name="type">The type.</param>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="false"/> when a live record now holds one of its unique values.</returns>
    public Task<bool> RestoreAsync(string type, Guid id, CancellationToken cancellationToken);

    /// <summary>Determines whether other records, live or deleted, still point at a record.</summary>
    /// <param name="type">The type.</param>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when it is referenced.</returns>
    public Task<bool> IsReferencedAsync(string type, Guid id, CancellationToken cancellationToken);

    /// <summary>Destroys a deleted record for good.</summary>
    /// <param name="type">The type.</param>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="false"/> when a database constraint refuses it.</returns>
    public Task<bool> PurgeAsync(string type, Guid id, CancellationToken cancellationToken);
}
