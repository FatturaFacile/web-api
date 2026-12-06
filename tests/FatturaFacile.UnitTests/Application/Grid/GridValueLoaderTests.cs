// <copyright file="GridValueLoaderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Application.Grid;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Grid;

public sealed class GridValueLoaderTests
{
    [Fact]
    public async Task LoadAsync_CountsNullAndTextValues()
    {
        var rows = new[]
        {
            new GridRow { Name = "a" },
            new GridRow { Name = "a" },
            new GridRow { Name = null },
        }.AsQueryable();
        var executor = new FakeQueryExecutor();

        var values = await GridValueLoader.LoadAsync(rows, r => r.Name, executor, CancellationToken.None);

        Assert.Equal(2, values.Single(v => string.Equals(v.Value, "a", StringComparison.Ordinal)).Count);
        Assert.Equal(1, values.Single(v => string.Equals(v.Value, null, StringComparison.Ordinal)).Count);
        Assert.Equal(1, executor.ListCalls);
    }

    [Fact]
    public async Task LoadAsync_MergesValuesRenderingToTheSameText()
    {
        var instant = new DateTime(2026, 1, 1, 10, 0, 0, DateTimeKind.Utc);
        var rows = new[]
        {
            new GridRow { CreatedAt = instant.AddMilliseconds(1) },
            new GridRow { CreatedAt = instant.AddMilliseconds(2) },
            new GridRow { CreatedAt = instant.AddSeconds(1) },
        }.AsQueryable();

        var values = await GridValueLoader.LoadAsync(rows, r => r.CreatedAt, new FakeQueryExecutor(), CancellationToken.None);

        Assert.Equal(2, values.Count);
        Assert.Equal(2, values.Single(v => string.Equals(v.Value, "2026-01-01 10:00:00", StringComparison.Ordinal)).Count);
        Assert.Equal(1, values.Single(v => string.Equals(v.Value, "2026-01-01 10:00:01", StringComparison.Ordinal)).Count);
    }

    [Fact]
    public async Task LoadAsync_NullArguments_Throw()
    {
        Expression<Func<GridRow, string?>> selector = r => r.Name;
        var executor = new FakeQueryExecutor();

        await Assert.ThrowsAsync<ArgumentNullException>(() => GridValueLoader.LoadAsync(null!, selector, executor, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => GridValueLoader.LoadAsync<GridRow, string?>(GridRows.Query(), null!, executor, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => GridValueLoader.LoadAsync(GridRows.Query(), selector, null!, CancellationToken.None));
    }
}
