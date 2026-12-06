// <copyright file="IQueryExecutor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Abstractions;

/// <summary>
/// Executes a composed query asynchronously without the Application layer depending on a specific ORM.
/// </summary>
public interface IQueryExecutor
{
    /// <summary>
    /// Counts the rows of a query.
    /// </summary>
    /// <typeparam name="T">The row type.</typeparam>
    /// <param name="query">The query.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of rows.</returns>
    public Task<int> CountAsync<T>(IQueryable<T> query, CancellationToken cancellationToken);

    /// <summary>
    /// Materializes the rows of a query.
    /// </summary>
    /// <typeparam name="T">The row type.</typeparam>
    /// <param name="query">The query.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rows.</returns>
    public Task<IReadOnlyList<T>> ToListAsync<T>(IQueryable<T> query, CancellationToken cancellationToken);
}
