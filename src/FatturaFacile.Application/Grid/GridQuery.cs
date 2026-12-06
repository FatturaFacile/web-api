// <copyright file="GridQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;

namespace FatturaFacile.Application.Grid;

/// <summary>
/// Default <see cref="IGridQuery"/>: composes the grid expressions and executes them through <see cref="IQueryExecutor"/>.
/// </summary>
/// <param name="executor">The query executor.</param>
public sealed class GridQuery(IQueryExecutor executor) : IGridQuery
{
    /// <inheritdoc/>
    public Task<GridResult<TResult>> ExecuteAsync<TSource, TResult>(
        IQueryable<TSource> source,
        GridColumnMap<TSource> columns,
        GridRequest request,
        Func<IQueryable<TSource>, IQueryable<TResult>> projection,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(columns);
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(projection);
        return request.ValuesColumn is null
            ? PageAsync(source, columns, request, projection, cancellationToken)
            : ValuesAsync<TSource, TResult>(source, columns, request, cancellationToken);
    }

    private async Task<GridResult<TResult>> PageAsync<TSource, TResult>(
        IQueryable<TSource> source,
        GridColumnMap<TSource> columns,
        GridRequest request,
        Func<IQueryable<TSource>, IQueryable<TResult>> projection,
        CancellationToken cancellationToken)
    {
        var filtered = GridExpressions.ApplyFilters(source, columns, request);
        var total = await executor.CountAsync(filtered, cancellationToken).ConfigureAwait(false);
        var ordered = GridExpressions.ApplyOrder(filtered, columns, request);
        var pageQuery = projection(ordered.Skip((request.Page - 1) * request.PerPage).Take(request.PerPage));
        var items = await executor.ToListAsync(pageQuery, cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<TResult>(items, total, request.Page, request.PerPage));
    }

    private async Task<GridResult<TResult>> ValuesAsync<TSource, TResult>(
        IQueryable<TSource> source,
        GridColumnMap<TSource> columns,
        GridRequest request,
        CancellationToken cancellationToken)
    {
        var name = request.ValuesColumn!;
        if (!columns.TryGet(name, out var column) || column is null)
        {
            return GridResult.FromValues<TResult>(new GridValuesResult(name, [], Truncated: false));
        }

        var work = request.ValuesFiltered ? GridExpressions.ApplyFilters(source, columns, request) : source;
        var values = await column.LoadValues(work, executor, cancellationToken).ConfigureAwait(false);
        var sorted = values.OrderBy(v => v.Value, Comparer<string?>.Create(GridValueText.Compare)).ToList();
        var limited = sorted.Take(GridRequest.ValuesLimit).ToList();
        return GridResult.FromValues<TResult>(new GridValuesResult(name, limited.AsReadOnly(), sorted.Count > GridRequest.ValuesLimit));
    }
}
