// <copyright file="GridQueryTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Grid;

public sealed class GridQueryTests
{
    private readonly FakeQueryExecutor _executor = new();

    [Fact]
    public async Task ExecuteAsync_NullArguments_Throw()
    {
        var query = new GridQuery(_executor);
        var columns = GridRows.Columns();

        await Assert.ThrowsAsync<ArgumentNullException>(() => query.ExecuteAsync<GridRow, string?>(null!, columns, GridRequest.Default, q => q.Select(r => r.Name)));
        await Assert.ThrowsAsync<ArgumentNullException>(() => query.ExecuteAsync<GridRow, string?>(GridRows.Query(), null!, GridRequest.Default, q => q.Select(r => r.Name)));
        await Assert.ThrowsAsync<ArgumentNullException>(() => query.ExecuteAsync<GridRow, string?>(GridRows.Query(), columns, null!, q => q.Select(r => r.Name)));
        await Assert.ThrowsAsync<ArgumentNullException>(() => query.ExecuteAsync<GridRow, string?>(GridRows.Query(), columns, GridRequest.Default, null!));
    }

    [Fact]
    public async Task ExecuteAsync_PageRequest_FiltersCountsOrdersPagesAndProjects()
    {
        var request = new GridRequest(page: 2, perPage: 2)
        {
            SortBy = "amount",
            Filters = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { ["amount"] = ["5", "10", "20"] },
        };

        var result = await new GridQuery(_executor).ExecuteAsync(GridRows.Query(), GridRows.Columns(), request, q => q.Select(r => r.Amount));

        Assert.False(result.IsValues);
        Assert.NotNull(result.Page);
        Assert.Equal(4, result.Page.Total);
        Assert.Equal(2, result.Page.CurrentPage);
        Assert.Equal(2, result.Page.PerPage);
        Assert.Equal([10m, 20m], result.Page.Items);
        Assert.Equal(1, _executor.CountCalls);
        Assert.Equal(1, _executor.ListCalls);
    }

    [Fact]
    public async Task ExecuteAsync_PageBeyondData_ReturnsEmptyItemsWithTotal()
    {
        var result = await new GridQuery(_executor).ExecuteAsync(GridRows.Query(), GridRows.Columns(), new GridRequest(page: 9), q => q);

        Assert.NotNull(result.Page);
        Assert.Empty(result.Page.Items);
        Assert.Equal(4, result.Page.Total);
        Assert.Null(result.Page.From);
    }

    [Fact]
    public async Task ExecuteAsync_ValuesOfUnknownColumn_ReturnsEmptyValues()
    {
        var request = new GridRequest { ValuesColumn = "missing" };

        var result = await new GridQuery(_executor).ExecuteAsync(GridRows.Query(), GridRows.Columns(), request, q => q);

        Assert.True(result.IsValues);
        Assert.NotNull(result.Values);
        Assert.Equal("missing", result.Values.Column);
        Assert.Empty(result.Values.Values);
        Assert.False(result.Values.Truncated);
        Assert.Equal(0, _executor.ListCalls);
    }

    [Fact]
    public async Task ExecuteAsync_ValuesOfColumn_IgnoresFiltersAndSortsNullsLast()
    {
        var request = new GridRequest
        {
            ValuesColumn = "name",
            Filters = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { ["status"] = ["active"] },
        };

        var result = await new GridQuery(_executor).ExecuteAsync(GridRows.Query(), GridRows.Columns(), request, q => q);

        Assert.NotNull(result.Values);
        Assert.Equal("name", result.Values.Column);
        Assert.Equal([string.Empty, "alpha", "beta", null], result.Values.Values.Select(v => v.Value));
        Assert.All(result.Values.Values, v => Assert.Equal(1, v.Count));
        Assert.False(result.Values.Truncated);
        Assert.Null(result.Page);
    }

    [Fact]
    public async Task ExecuteAsync_FilteredValues_AppliesFilters()
    {
        var request = new GridRequest
        {
            ValuesColumn = "name",
            ValuesFiltered = true,
            Filters = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { ["status"] = ["active"] },
        };

        var result = await new GridQuery(_executor).ExecuteAsync(GridRows.Query(), GridRows.Columns(), request, q => q);

        Assert.Equal(["alpha", "beta"], result.Values!.Values.Select(v => v.Value));
    }

    [Fact]
    public async Task ExecuteAsync_TooManyValues_TruncatesToLimit()
    {
        var rows = Enumerable.Range(0, GridRequest.ValuesLimit + 5).Select(i => new GridRow { Amount = i }).AsQueryable();
        var request = new GridRequest { ValuesColumn = "amount" };

        var result = await new GridQuery(_executor).ExecuteAsync(rows, GridRows.Columns(), request, q => q);

        Assert.NotNull(result.Values);
        Assert.True(result.Values.Truncated);
        Assert.Equal(GridRequest.ValuesLimit, result.Values.Values.Count);
        Assert.Equal("0", result.Values.Values[0].Value);
        Assert.Equal("2", result.Values.Values[2].Value);
    }
}
