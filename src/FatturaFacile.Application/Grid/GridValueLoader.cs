// <copyright file="GridValueLoader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Application.Abstractions;

namespace FatturaFacile.Application.Grid;

/// <summary>
/// Loads the distinct values of a column with a single grouped query.
/// </summary>
public static class GridValueLoader
{
    /// <summary>
    /// Loads the distinct values of a column and the number of rows holding each, formatted as text.
    /// </summary>
    /// <typeparam name="T">The row type.</typeparam>
    /// <typeparam name="TValue">The column type.</typeparam>
    /// <param name="source">The query.</param>
    /// <param name="selector">The selector of the column.</param>
    /// <param name="executor">The query executor.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The values, unordered.</returns>
    public static Task<IReadOnlyList<GridValue>> LoadAsync<T, TValue>(
        IQueryable<T> source,
        Expression<Func<T, TValue>> selector,
        IQueryExecutor executor,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);
        ArgumentNullException.ThrowIfNull(executor);
        return LoadCoreAsync(source, selector, executor, cancellationToken);
    }

    private static async Task<IReadOnlyList<GridValue>> LoadCoreAsync<T, TValue>(
        IQueryable<T> source,
        Expression<Func<T, TValue>> selector,
        IQueryExecutor executor,
        CancellationToken cancellationToken)
    {
        var grouped = source
            .Select(selector)
            .GroupBy(value => value)
            .Select(group => new GridValueCount<TValue>(group.Key, group.Count()));
        var rows = await executor.ToListAsync(grouped, cancellationToken).ConfigureAwait(false);

        // Distinct typed values may render to the same text; their counts are merged.
        var merged = rows
            .GroupBy(row => GridValueText.Format(row.Value), StringComparer.Ordinal)
            .Select(group => new GridValue(group.Key, group.Sum(row => row.Count)))
            .ToList();
        return merged.AsReadOnly();
    }
}
