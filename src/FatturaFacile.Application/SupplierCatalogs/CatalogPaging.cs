// <copyright file="CatalogPaging.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Pages the lists of the module (25 rows by default, at most 200).</summary>
/// <param name="executor">Runs the queries.</param>
public sealed class CatalogPaging(IQueryExecutor executor)
{
    /// <summary>Runs the page async operation.</summary>
    /// <typeparam name="TSource">The type of the queried rows.</typeparam>
    /// <typeparam name="TResult">The type of the returned rows.</typeparam>
    /// <param name="query">The query.</param>
    /// <param name="page">The page.</param>
    /// <param name="perPage">The per page.</param>
    /// <param name="map">The map.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result of the page async operation.</returns>
    public Task<GridPagedResult<TResult>> PageAsync<TSource, TResult>(IQueryable<TSource> query, int? page, int? perPage, Func<IReadOnlyList<TSource>, Task<IReadOnlyList<TResult>>> map, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentNullException.ThrowIfNull(map);
        return PageCoreAsync(query, page, perPage, map, cancellationToken);
    }

    private async Task<GridPagedResult<TResult>> PageCoreAsync<TSource, TResult>(IQueryable<TSource> query, int? page, int? perPage, Func<IReadOnlyList<TSource>, Task<IReadOnlyList<TResult>>> map, CancellationToken cancellationToken)
    {
        var current = Math.Max(1, page ?? 1);
        var size = perPage is not { } requested || requested <= 0 ? 25 : Math.Min(requested, 200);
        var total = await executor.CountAsync(query, cancellationToken).ConfigureAwait(false);
        var rows = await executor.ToListAsync(query.Skip((current - 1) * size).Take(size), cancellationToken).ConfigureAwait(false);
        return new GridPagedResult<TResult>(await map(rows).ConfigureAwait(false), total, current, size);
    }
}
