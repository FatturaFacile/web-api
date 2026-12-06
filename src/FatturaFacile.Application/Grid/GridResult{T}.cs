// <copyright file="GridResult{T}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Grid;

/// <summary>
/// The outcome of a grid request: either a page of rows or, for "grid_values", the distinct values of a column.
/// Instances are created by <see cref="GridResult"/>.
/// </summary>
/// <typeparam name="T">The row type.</typeparam>
public sealed class GridResult<T>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GridResult{T}"/> class.
    /// </summary>
    /// <param name="page">The page, when the request asked for rows.</param>
    /// <param name="values">The distinct values, when the request asked for "grid_values".</param>
    internal GridResult(GridPagedResult<T>? page, GridValuesResult? values)
    {
        Page = page;
        Values = values;
    }

    /// <summary>
    /// Gets the page, when the request asked for rows.
    /// </summary>
    public GridPagedResult<T>? Page { get; }

    /// <summary>
    /// Gets the distinct values, when the request asked for "grid_values".
    /// </summary>
    public GridValuesResult? Values { get; }

    /// <summary>
    /// Gets a value indicating whether the result holds distinct values instead of a page.
    /// </summary>
    public bool IsValues => Values is not null;
}
