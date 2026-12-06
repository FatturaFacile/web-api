// <copyright file="GridResultMapping.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Grid;

/// <summary>
/// Maps the rows of a grid result, for lists whose projection cannot run in the database.
/// </summary>
public static class GridResultMapping
{
    /// <summary>
    /// Maps the rows of a page; the column values of a "grid_values" request are returned unchanged.
    /// </summary>
    /// <typeparam name="TFrom">The source row type.</typeparam>
    /// <typeparam name="TTo">The target row type.</typeparam>
    /// <param name="result">The grid result.</param>
    /// <param name="selector">The row mapping.</param>
    /// <returns>The mapped result.</returns>
    public static GridResult<TTo> Map<TFrom, TTo>(this GridResult<TFrom> result, Func<TFrom, TTo> selector)
    {
        ArgumentNullException.ThrowIfNull(result);
        ArgumentNullException.ThrowIfNull(selector);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<TTo>(values);
        }

        var page = result.Page!;
        return GridResult.FromPage(new GridPagedResult<TTo>([.. page.Items.Select(selector)], page.Total, page.CurrentPage, page.PerPage));
    }
}
