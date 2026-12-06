// <copyright file="IIdempotencyStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;

namespace FatturaFacile.Application.Abstractions;

/// <summary>
/// Persists the idempotency records of mutating requests. Implementations write immediately, outside the unit of
/// work of the request, so a concurrent retry sees the in-progress record.
/// </summary>
public interface IIdempotencyStore
{
    /// <summary>
    /// Finds the record of a user and key.
    /// </summary>
    /// <param name="userId">The user.</param>
    /// <param name="key">The idempotency key.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The record, or <see langword="null"/>.</returns>
    public Task<IdempotencyRecord?> FindAsync(Guid userId, string key, CancellationToken cancellationToken);

    /// <summary>
    /// Inserts the in-progress record of a request.
    /// </summary>
    /// <param name="record">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="false"/> when a record with the same user and key already exists (a concurrent request).</returns>
    public Task<bool> TryBeginAsync(IdempotencyRecord record, CancellationToken cancellationToken);

    /// <summary>
    /// Saves the response stored on a record.
    /// </summary>
    /// <param name="record">The completed record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the record is saved.</returns>
    public Task CompleteAsync(IdempotencyRecord record, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes a record (expired, failed or not storable).
    /// </summary>
    /// <param name="record">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the record is deleted.</returns>
    public Task RemoveAsync(IdempotencyRecord record, CancellationToken cancellationToken);
}
