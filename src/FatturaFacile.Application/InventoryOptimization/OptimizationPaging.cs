// <copyright file="OptimizationPaging.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The optimization paging.</summary>
public static class OptimizationPaging
{
    /// <summary>The default per page.</summary>
    public const int DefaultPerPage = 25;

    /// <summary>The max per page.</summary>
    public const int MaxPerPage = 200;

    /// <summary>Runs the of operation.</summary>
    /// <typeparam name="T">The type.</typeparam>
    /// <param name="rows">The rows.</param>
    /// <param name="page">The page.</param>
    /// <param name="perPage">The per page.</param>
    /// <returns>The result.</returns>
    public static GridPagedResult<T> Of<T>(IReadOnlyList<T> rows, int? page, int? perPage)
    {
        ArgumentNullException.ThrowIfNull(rows);
        var number = Math.Max(1, page ?? 1);
        var size = Math.Clamp(perPage ?? DefaultPerPage, 1, MaxPerPage);
        var skipped = (int)Math.Min(int.MaxValue, (number - 1L) * size);
        return new GridPagedResult<T>([.. rows.Skip(skipped).Take(size)], rows.Count, number, size);
    }
}
