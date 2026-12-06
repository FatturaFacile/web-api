// <copyright file="IGridQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Grid;

/// <summary>
/// Server-side engine of every grid (Laravel "GridQuery"): filters, sorting, grouping and distinct column values over
/// the whole dataset of a list query, then pagination.
/// </summary>
public interface IGridQuery
{
    /// <summary>
    /// Runs a grid request over a query and projects the page rows.
    /// </summary>
    /// <typeparam name="TSource">The row type of the query.</typeparam>
    /// <typeparam name="TResult">The row type of the page.</typeparam>
    /// <param name="source">The base query (already scoped by tenant, company and soft delete).</param>
    /// <param name="columns">The column whitelist.</param>
    /// <param name="request">The grid request.</param>
    /// <param name="projection">The projection applied to the page rows, after filtering, ordering and paging.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of projected rows, or the distinct values of a column for "grid_values".</returns>
    public Task<GridResult<TResult>> ExecuteAsync<TSource, TResult>(
        IQueryable<TSource> source,
        GridColumnMap<TSource> columns,
        GridRequest request,
        Func<IQueryable<TSource>, IQueryable<TResult>> projection,
        CancellationToken cancellationToken = default);
}
