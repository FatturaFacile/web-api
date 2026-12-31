// <copyright file="DangerousGoodsPaging.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Pages an already filtered and ordered list.</summary>
public static class DangerousGoodsPaging
{
    /// <summary>Takes a page.</summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="items">All items.</param>
    /// <param name="number">The page number.</param>
    /// <param name="perPage">The page size.</param>
    /// <returns>The paged result.</returns>
    public static GridPagedResult<T> Page<T>(IReadOnlyList<T> items, int? number, int? perPage)
    {
        ArgumentNullException.ThrowIfNull(items);
        var size = Math.Clamp(perPage ?? 25, 1, 100);
        var current = Math.Max(1, number ?? 1);
        return new GridPagedResult<T>([.. items.Skip((int)Math.Min(int.MaxValue, (long)(current - 1) * size)).Take(size)], items.Count, current, size);
    }
}
