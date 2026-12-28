// <copyright file="PlatformDataSourceOf.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>The dataset of an entity.</summary>
/// <typeparam name="T">The entity.</typeparam>
/// <param name="executor">The query executor.</param>
/// <param name="filtered">Builds the filtered query.</param>
/// <param name="columns">The exported columns and their values.</param>
/// <param name="sorts">The sortable columns.</param>
public sealed class PlatformDataSourceOf<T>(
    IQueryExecutor executor,
    Func<DataFilter, IQueryable<T>> filtered,
    IReadOnlyList<(string Name, Func<T, object?> Value)> columns,
    IReadOnlyDictionary<string, Func<IQueryable<T>, bool, IOrderedQueryable<T>>> sorts)
    : PlatformDataSource
    where T : BaseEnterpriseEntity
{
    /// <inheritdoc/>
    public override IReadOnlyList<string> Columns { get; } = [.. columns.Select(c => c.Name)];

    /// <inheritdoc/>
    public override IReadOnlyList<string> Sortable { get; } = [.. sorts.Keys];

    /// <inheritdoc/>
    public override Task<int> CountAsync(DataFilter filter, CancellationToken cancellationToken) => executor.CountAsync(filtered(filter), cancellationToken);

    /// <inheritdoc/>
    public override async Task<IReadOnlyList<object?[]>> PageAsync(DataFilter filter, string? sort, bool descending, int skip, int take, CancellationToken cancellationToken)
    {
        var order = sort is not null && sorts.TryGetValue(sort, out var chosen) ? chosen : sorts[DefaultSort];
        var sorted = order(filtered(filter), descending);
        var stable = descending ? sorted.ThenByDescending(e => e.Id) : sorted.ThenBy(e => e.Id);
        var rows = await executor.ToListAsync(stable.Skip(skip).Take(take), cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(Cells)];
    }

    /// <inheritdoc/>
    public override async Task<IReadOnlyList<(Guid Id, object?[] Cells)>> AfterAsync(DataFilter filter, Guid? after, bool descending, int take, CancellationToken cancellationToken)
    {
        var query = filtered(filter);
        if (after is { } last)
        {
            query = descending ? query.Where(e => e.Id.CompareTo(last) < 0) : query.Where(e => e.Id.CompareTo(last) > 0);
        }

        query = descending ? query.OrderByDescending(e => e.Id) : query.OrderBy(e => e.Id);
        var rows = await executor.ToListAsync(query.Take(take), cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(e => (e.Id, Cells(e)))];
    }

    private object?[] Cells(T entity) => [.. columns.Select(c => c.Value(entity))];
}
