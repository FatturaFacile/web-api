// <copyright file="GridColumnMap{T}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;

namespace FatturaFacile.Application.Grid;

/// <summary>
/// The whitelist of the columns a grid exposes (Laravel "gridColumns()"): only mapped columns are filtered, sorted,
/// grouped or listed; unknown names in the query string are ignored.
/// </summary>
/// <typeparam name="T">The row type.</typeparam>
public sealed class GridColumnMap<T>
{
    private readonly Dictionary<string, GridColumn<T>> _columns = [with(StringComparer.Ordinal)];

    /// <summary>
    /// Gets the mapped columns.
    /// </summary>
    public IReadOnlyCollection<GridColumn<T>> Columns => _columns.Values;

    /// <summary>
    /// Maps a column.
    /// </summary>
    /// <typeparam name="TValue">The value type.</typeparam>
    /// <param name="name">The column name used in the query string, for example "legal_name".</param>
    /// <param name="selector">The selector of the value; it must be translatable by the query provider.</param>
    /// <returns>The map, for chaining.</returns>
    /// <exception cref="ArgumentException">The name is not a valid column name or is already mapped.</exception>
    public GridColumnMap<T> Add<TValue>(string name, Expression<Func<T, TValue>> selector)
    {
        ArgumentNullException.ThrowIfNull(selector);
        if (!GridRequest.IsColumnName(name))
        {
            throw new ArgumentException("The column name is not valid.", nameof(name));
        }

        var column = new GridColumn<T>(
            name,
            selector,
            (query, executor, cancellationToken) => GridValueLoader.LoadAsync(query, selector, executor, cancellationToken));

        return _columns.TryAdd(name, column) ? this : throw new ArgumentException("The column is already mapped.", nameof(name));
    }

    /// <summary>
    /// Finds a mapped column.
    /// </summary>
    /// <param name="name">The column name.</param>
    /// <param name="column">The column, when mapped.</param>
    /// <returns><see langword="true"/> when the column is mapped.</returns>
    public bool TryGet(string? name, out GridColumn<T>? column)
    {
        column = null;
        return name is not null && _columns.TryGetValue(name, out column);
    }
}
