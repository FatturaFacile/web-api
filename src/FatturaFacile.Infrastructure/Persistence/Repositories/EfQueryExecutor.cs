// <copyright file="EfQueryExecutor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;

namespace FatturaFacile.Infrastructure.Persistence.Repositories;

/// <summary>
/// Executes queries asynchronously with EF Core, and synchronously for in-memory LINQ providers.
/// </summary>
public sealed class EfQueryExecutor : IQueryExecutor
{
    /// <inheritdoc/>
    public Task<int> CountAsync<T>(IQueryable<T> query, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);
        return query.Provider is IAsyncQueryProvider
            ? query.CountAsync(cancellationToken)
            : Task.FromResult(query.Count());
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<T>> ToListAsync<T>(IQueryable<T> query, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);
        return query.Provider is IAsyncQueryProvider
            ? MaterializeAsync(query, cancellationToken)
            : Task.FromResult<IReadOnlyList<T>>(query.ToList().AsReadOnly());
    }

    private static async Task<IReadOnlyList<T>> MaterializeAsync<T>(IQueryable<T> query, CancellationToken cancellationToken)
    {
        var rows = await query.ToListAsync(cancellationToken).ConfigureAwait(false);
        return rows.AsReadOnly();
    }
}
