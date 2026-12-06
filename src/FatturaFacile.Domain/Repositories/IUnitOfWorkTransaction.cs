// <copyright file="IUnitOfWorkTransaction.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Repositories;

/// <summary>
/// A database transaction opened by <see cref="IUnitOfWork.BeginTransactionAsync(CancellationToken)"/>. Disposing it
/// without committing rolls it back.
/// </summary>
public interface IUnitOfWorkTransaction : IAsyncDisposable
{
    /// <summary>
    /// Commits the transaction.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the transaction is committed.</returns>
    public Task CommitAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Rolls the transaction back.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the transaction is rolled back.</returns>
    public Task RollbackAsync(CancellationToken cancellationToken = default);
}
