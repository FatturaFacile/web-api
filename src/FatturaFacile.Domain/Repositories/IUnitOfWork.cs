// <copyright file="IUnitOfWork.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Repositories;

/// <summary>
/// Unit of work over the repositories of a scope: flushes the tracked changes and manages the database transaction.
/// </summary>
public interface IUnitOfWork
{
    /// <summary>
    /// Gets a value indicating whether a transaction is currently open.
    /// </summary>
    public bool HasActiveTransaction { get; }

    /// <summary>
    /// Persists every tracked change.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of state entries written.</returns>
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Opens a database transaction that groups the following saves.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The transaction; dispose it to roll back when it was not committed.</returns>
    public Task<IUnitOfWorkTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Forgets every change that was not saved. Call it after a transaction was rolled back, before going on with other work.
    /// </summary>
    public void DiscardChanges();
}
