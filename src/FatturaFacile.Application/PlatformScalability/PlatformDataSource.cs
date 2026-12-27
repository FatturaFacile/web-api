// <copyright file="PlatformDataSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>A tenant dataset that can be paged, sorted, searched, streamed and exported through whitelisted columns.</summary>
public abstract class PlatformDataSource
{
    /// <summary>Gets the dataset key.</summary>
    public required string Key { get; init; }

    /// <summary>Gets the module whose read access guards the dataset.</summary>
    public required string Module { get; init; }

    /// <summary>Gets the exported columns.</summary>
    public abstract IReadOnlyList<string> Columns { get; }

    /// <summary>Gets the sortable columns.</summary>
    public abstract IReadOnlyList<string> Sortable { get; }

    /// <summary>Gets the filterable columns.</summary>
    public required IReadOnlyList<string> Filterable { get; init; }

    /// <summary>Gets the searched columns.</summary>
    public required IReadOnlyList<string> Searchable { get; init; }

    /// <summary>Gets the sort used when none or an unknown one is asked.</summary>
    public required string DefaultSort { get; init; }

    /// <summary>Counts the matching rows.</summary>
    /// <param name="filter">The filters.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The count.</returns>
    public abstract Task<int> CountAsync(DataFilter filter, CancellationToken cancellationToken);

    /// <summary>Reads a sorted page.</summary>
    /// <param name="filter">The filters.</param>
    /// <param name="sort">The sort column; unknown values use the default.</param>
    /// <param name="descending">Whether to sort descending.</param>
    /// <param name="skip">The rows to skip.</param>
    /// <param name="take">The most rows.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The rows.</returns>
    public abstract Task<IReadOnlyList<object?[]>> PageAsync(DataFilter filter, string? sort, bool descending, int skip, int take, CancellationToken cancellationToken);

    /// <summary>Reads the rows following a row in identifier (creation) order: constant cost at any depth.</summary>
    /// <param name="filter">The filters.</param>
    /// <param name="after">The last identifier already read.</param>
    /// <param name="descending">Whether to go from the newest.</param>
    /// <param name="take">The most rows.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The rows with their identifiers.</returns>
    public abstract Task<IReadOnlyList<(Guid Id, object?[] Cells)>> AfterAsync(DataFilter filter, Guid? after, bool descending, int take, CancellationToken cancellationToken);
}
