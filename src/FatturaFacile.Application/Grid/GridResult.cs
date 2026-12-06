// <copyright file="GridResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Grid;

/// <summary>
/// Factory of <see cref="GridResult{T}"/>.
/// </summary>
public static class GridResult
{
    /// <summary>
    /// Wraps a page.
    /// </summary>
    /// <typeparam name="T">The row type.</typeparam>
    /// <param name="page">The page.</param>
    /// <returns>The result.</returns>
    public static GridResult<T> FromPage<T>(GridPagedResult<T> page)
    {
        ArgumentNullException.ThrowIfNull(page);
        return new GridResult<T>(page, values: null);
    }

    /// <summary>
    /// Wraps distinct values.
    /// </summary>
    /// <typeparam name="T">The row type the grid would have returned.</typeparam>
    /// <param name="values">The values.</param>
    /// <returns>The result.</returns>
    public static GridResult<T> FromValues<T>(GridValuesResult values)
    {
        ArgumentNullException.ThrowIfNull(values);
        return new GridResult<T>(page: null, values);
    }
}
