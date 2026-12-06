// <copyright file="EfUnitOfWorkTransaction.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.Repositories;
using Microsoft.EntityFrameworkCore.Storage;

namespace FatturaFacile.Infrastructure.Persistence.Repositories;

/// <summary>
/// Wraps an EF Core database transaction; disposing it without commit rolls it back.
/// </summary>
/// <param name="transaction">The database transaction.</param>
public sealed class EfUnitOfWorkTransaction(IDbContextTransaction transaction) : IUnitOfWorkTransaction
{
    /// <inheritdoc/>
    public Task CommitAsync(CancellationToken cancellationToken = default) => transaction.CommitAsync(cancellationToken);

    /// <inheritdoc/>
    public Task RollbackAsync(CancellationToken cancellationToken = default) => transaction.RollbackAsync(cancellationToken);

    /// <inheritdoc/>
    [SuppressMessage("IDisposableAnalyzers.Correctness", "IDISP007:Don't dispose injected", Justification = "The wrapper owns the transaction it was created with.")]
    public ValueTask DisposeAsync() => transaction.DisposeAsync();
}
