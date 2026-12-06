// <copyright file="FakeQueryExecutor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// Materializes queries synchronously with LINQ to Objects.
/// </summary>
public sealed class FakeQueryExecutor : IQueryExecutor
{
    public int CountCalls { get; private set; }

    public int ListCalls { get; private set; }

    public Task<int> CountAsync<T>(IQueryable<T> query, CancellationToken cancellationToken)
    {
        CountCalls++;
        return Task.FromResult(query.Count());
    }

    public Task<IReadOnlyList<T>> ToListAsync<T>(IQueryable<T> query, CancellationToken cancellationToken)
    {
        ListCalls++;
        IReadOnlyList<T> items = [.. query];
        return Task.FromResult(items);
    }
}
