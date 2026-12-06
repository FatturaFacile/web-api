// <copyright file="GridExpressions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;

namespace FatturaFacile.Application.Grid;

/// <summary>
/// Builds the filter and order expressions of a grid as portable, translatable LINQ (identical on SQLite and PostgreSQL).
/// </summary>
public static class GridExpressions
{
    /// <summary>
    /// Applies the value-list and "contains" filters of a request.
    /// </summary>
    /// <typeparam name="T">The row type.</typeparam>
    /// <param name="source">The query.</param>
    /// <param name="columns">The column whitelist.</param>
    /// <param name="request">The grid request.</param>
    /// <returns>The filtered query.</returns>
    public static IQueryable<T> ApplyFilters<T>(IQueryable<T> source, GridColumnMap<T> columns, GridRequest request)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(columns);
        ArgumentNullException.ThrowIfNull(request);

        foreach (var (name, values) in request.Filters)
        {
            if (columns.TryGet(name, out var column) && column is not null)
            {
                source = source.Where(BuildValueFilter(column, values));
            }
        }

        foreach (var (name, text) in request.Like)
        {
            if (columns.TryGet(name, out var column) && column is { IsText: true })
            {
                source = source.Where(BuildContainsFilter(column, text));
            }
        }

        return source;
    }

    /// <summary>
    /// Applies the group and sort order of a request: the group column ascending first, then the sort column, then
    /// the "id" column as tie-breaker; empty cells always come last. Without group or sort the query order is kept.
    /// </summary>
    /// <typeparam name="T">The row type.</typeparam>
    /// <param name="source">The query.</param>
    /// <param name="columns">The column whitelist.</param>
    /// <param name="request">The grid request.</param>
    /// <returns>The ordered query.</returns>
    public static IQueryable<T> ApplyOrder<T>(IQueryable<T> source, GridColumnMap<T> columns, GridRequest request)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(columns);
        ArgumentNullException.ThrowIfNull(request);

        _ = columns.TryGet(request.GroupBy, out var group);
        _ = columns.TryGet(request.SortBy, out var sort);
        if (group is null && sort is null)
        {
            return source;
        }

        var ordered = false;
        if (group is not null)
        {
            source = AppendOrder(source, group, descending: false, ref ordered);
        }

        if (sort is not null && !ReferenceEquals(sort, group))
        {
            source = AppendOrder(source, sort, request.SortDirection == GridSortDirection.Descending, ref ordered);
        }

        if (sort is not null
            && !string.Equals(sort.Name, "id", StringComparison.Ordinal)
            && columns.TryGet("id", out var id)
            && id is not null)
        {
            source = AppendOrder(source, id, descending: false, ref ordered);
        }

        return source;
    }

    /// <summary>
    /// Builds the filter of one column: the row value is one of the accepted values, or the cell is empty when the
    /// values include <see cref="GridRequest.EmptyToken"/>. Values that do not convert to the column type match nothing.
    /// </summary>
    /// <typeparam name="T">The row type.</typeparam>
    /// <param name="column">The column.</param>
    /// <param name="values">The accepted values.</param>
    /// <returns>The predicate.</returns>
    public static Expression<Func<T, bool>> BuildValueFilter<T>(GridColumn<T> column, IReadOnlyList<string> values)
    {
        ArgumentNullException.ThrowIfNull(column);
        ArgumentNullException.ThrowIfNull(values);

        var parameter = column.Selector.Parameters[0];
        var body = column.Selector.Body;
        var real = values.Where(v => !string.Equals(v, GridRequest.EmptyToken, StringComparison.Ordinal)).ToList();
        var wantsEmpty = real.Count != values.Count;

        Expression? predicate = null;
        var converted = new List<object?>();
        foreach (var text in real)
        {
            if (GridValueText.TryConvert(text, column.UnderlyingType, out var value) && !converted.Contains(value))
            {
                converted.Add(value);
            }
        }

        if (converted.Count > 0)
        {
            var array = Array.CreateInstance(column.ValueType, converted.Count);
            for (var i = 0; i < converted.Count; i++)
            {
                array.SetValue(converted[i], i);
            }

            predicate = Expression.Call(typeof(Enumerable), nameof(Enumerable.Contains), [column.ValueType], Expression.Constant(array), body);
        }

        if (wantsEmpty && column.IsNullable)
        {
            Expression empty = Expression.Equal(body, Expression.Constant(null, column.ValueType));
            if (column.IsText)
            {
                empty = Expression.OrElse(empty, Expression.Equal(body, Expression.Constant(string.Empty)));
            }

            predicate = predicate is null ? empty : Expression.OrElse(predicate, empty);
        }

        return Expression.Lambda<Func<T, bool>>(predicate ?? Expression.Constant(false), parameter);
    }

    /// <summary>
    /// Builds the case-insensitive "contains" filter of a text column.
    /// </summary>
    /// <typeparam name="T">The row type.</typeparam>
    /// <param name="column">The text column.</param>
    /// <param name="text">The searched text.</param>
    /// <returns>The predicate.</returns>
    /// <exception cref="ArgumentException">The column is not text.</exception>
    public static Expression<Func<T, bool>> BuildContainsFilter<T>(GridColumn<T> column, string text)
    {
        ArgumentNullException.ThrowIfNull(column);
        ArgumentNullException.ThrowIfNull(text);
        if (!column.IsText)
        {
            throw new ArgumentException("A contains filter needs a text column.", nameof(column));
        }

        var parameter = column.Selector.Parameters[0];
        var body = column.Selector.Body;
        var lower = Expression.Call(body, typeof(string).GetMethod(nameof(string.ToLower), Type.EmptyTypes)!);
        var contains = Expression.Call(
            lower,
            typeof(string).GetMethod(nameof(string.Contains), [typeof(string)])!,
            Expression.Constant(text.ToLowerInvariant()));
        var predicate = Expression.AndAlso(Expression.NotEqual(body, Expression.Constant(null, typeof(string))), contains);
        return Expression.Lambda<Func<T, bool>>(predicate, parameter);
    }

    private static IQueryable<T> AppendOrder<T>(IQueryable<T> source, GridColumn<T> column, bool descending, ref bool ordered)
    {
        var parameter = column.Selector.Parameters[0];
        var body = column.Selector.Body;

        if (column.IsNullable)
        {
            var nullsLast = Expression.Lambda(
                Expression.Condition(Expression.Equal(body, Expression.Constant(null, column.ValueType)), Expression.Constant(1), Expression.Constant(0)),
                parameter);
            source = Order(source, nullsLast, ordered ? nameof(Queryable.ThenBy) : nameof(Queryable.OrderBy));
            ordered = true;
        }

        var method = (ordered, descending) switch
        {
            (false, false) => nameof(Queryable.OrderBy),
            (false, true) => nameof(Queryable.OrderByDescending),
            (true, false) => nameof(Queryable.ThenBy),
            (true, true) => nameof(Queryable.ThenByDescending),
        };
        ordered = true;
        return Order(source, column.Selector, method);
    }

    private static IQueryable<T> Order<T>(IQueryable<T> source, LambdaExpression key, string method) =>
        source.Provider.CreateQuery<T>(
            Expression.Call(typeof(Queryable), method, [typeof(T), key.ReturnType], source.Expression, Expression.Quote(key)));
}
