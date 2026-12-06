// <copyright file="GridColumnMapTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Grid;

public sealed class GridColumnMapTests
{
    [Fact]
    public void Add_RegistersColumnsAndReturnsSameMap()
    {
        var map = new GridColumnMap<GridRow>();

        var returned = map.Add("name", r => r.Name).Add("company.code", r => r.Status);

        Assert.Same(map, returned);
        Assert.Equal(["name", "company.code"], map.Columns.Select(c => c.Name));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("1abc")]
    [InlineData("a-b")]
    public void Add_InvalidName_Throws(string? name)
    {
        var map = new GridColumnMap<GridRow>();

        var exception = Assert.Throws<ArgumentException>(() => map.Add(name!, r => r.Name));

        Assert.Equal("name", exception.ParamName);
    }

    [Fact]
    public void Add_DuplicateName_Throws()
    {
        var map = new GridColumnMap<GridRow>().Add("name", r => r.Name);

        Assert.Throws<ArgumentException>(() => map.Add("name", r => r.Amount));
    }

    [Fact]
    public void Add_NullSelector_Throws() =>
        Assert.Throws<ArgumentNullException>(() => new GridColumnMap<GridRow>().Add<string>("name", null!));

    [Fact]
    public void TryGet_KnownColumn_ReturnsIt()
    {
        var map = GridRows.Columns();

        Assert.True(map.TryGet("amount", out var column));
        Assert.NotNull(column);
        Assert.Equal("amount", column.Name);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("missing")]
    [InlineData("AMOUNT")]
    public void TryGet_UnknownColumn_ReturnsFalse(string? name)
    {
        Assert.False(GridRows.Columns().TryGet(name, out var column));
        Assert.Null(column);
    }

    [Fact]
    public async Task LoadValues_GroupsDistinctValuesWithCounts()
    {
        Assert.True(GridRows.Columns().TryGet("status", out var column));

        var values = await column!.LoadValues(GridRows.Query(), new FakeQueryExecutor(), CancellationToken.None);

        Assert.Equal(2, values.Single(v => string.Equals(v.Value, "Active", StringComparison.Ordinal)).Count);
        Assert.Equal(1, values.Single(v => string.Equals(v.Value, "Draft", StringComparison.Ordinal)).Count);
        Assert.Equal(1, values.Single(v => string.Equals(v.Value, "Closed", StringComparison.Ordinal)).Count);
    }
}
