// <copyright file="GridPagedResult{T}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Grid;

/// <summary>
/// A page of a grid with the Laravel "LengthAwarePaginator" metadata.
/// </summary>
/// <typeparam name="T">The row type.</typeparam>
public sealed record GridPagedResult<T>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GridPagedResult{T}"/> class.
    /// </summary>
    /// <param name="items">The rows of the page.</param>
    /// <param name="total">The number of rows of the whole (filtered) dataset.</param>
    /// <param name="currentPage">The 1-based page.</param>
    /// <param name="perPage">The page size.</param>
    public GridPagedResult(IReadOnlyList<T> items, int total, int currentPage, int perPage)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentOutOfRangeException.ThrowIfNegative(total);
        ArgumentOutOfRangeException.ThrowIfLessThan(currentPage, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(perPage, 1);

        Items = items;
        Total = total;
        CurrentPage = currentPage;
        PerPage = perPage;
        LastPage = Math.Max(1, (int)Math.Ceiling(total / (double)perPage));
        From = items.Count == 0 ? null : ((currentPage - 1) * perPage) + 1;
        To = From is null ? null : From + items.Count - 1;
    }

    /// <summary>
    /// Gets the rows of the page.
    /// </summary>
    public IReadOnlyList<T> Items { get; }

    /// <summary>
    /// Gets the number of rows of the whole (filtered) dataset.
    /// </summary>
    public int Total { get; }

    /// <summary>
    /// Gets the 1-based page.
    /// </summary>
    public int CurrentPage { get; }

    /// <summary>
    /// Gets the page size.
    /// </summary>
    public int PerPage { get; }

    /// <summary>
    /// Gets the last page (at least 1).
    /// </summary>
    public int LastPage { get; }

    /// <summary>
    /// Gets the 1-based position of the first row of the page, or <see langword="null"/> when the page is empty.
    /// </summary>
    public int? From { get; }

    /// <summary>
    /// Gets the 1-based position of the last row of the page, or <see langword="null"/> when the page is empty.
    /// </summary>
    public int? To { get; }

    /// <summary>
    /// Builds the "meta" object of the response envelope.
    /// </summary>
    /// <returns>The pagination metadata with snake_case keys.</returns>
    public IReadOnlyDictionary<string, object?> ToMeta() => new Dictionary<string, object?>(StringComparer.Ordinal)
    {
        ["current_page"] = CurrentPage,
        ["from"] = From,
        ["last_page"] = LastPage,
        ["per_page"] = PerPage,
        ["to"] = To,
        ["total"] = Total,
    };
}
