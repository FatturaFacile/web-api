// <copyright file="GridColumnTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Grid;

public sealed class GridColumnTests
{
    private static readonly Func<IQueryable<GridRow>, IQueryExecutor, CancellationToken, Task<IReadOnlyList<GridValue>>> Loader =
        (_, _, _) => Task.FromResult<IReadOnlyList<GridValue>>([]);

    [Fact]
    public void Constructor_TextColumn_ExposesMetadata()
    {
        Expression<Func<GridRow, string?>> selector = r => r.Name;

        var column = new GridColumn<GridRow>("name", selector, Loader);

        Assert.Equal("name", column.Name);
        Assert.Same(selector, column.Selector);
        Assert.Same(Loader, column.LoadValues);
        Assert.Equal(typeof(string), column.ValueType);
        Assert.Equal(typeof(string), column.UnderlyingType);
        Assert.True(column.IsNullable);
        Assert.True(column.IsText);
    }

    [Fact]
    public void Constructor_NullableValueColumn_UnwrapsUnderlyingType()
    {
        Expression<Func<GridRow, int?>> selector = r => r.Quantity;

        var column = new GridColumn<GridRow>("quantity", selector, Loader);

        Assert.Equal(typeof(int?), column.ValueType);
        Assert.Equal(typeof(int), column.UnderlyingType);
        Assert.True(column.IsNullable);
        Assert.False(column.IsText);
    }

    [Fact]
    public void Constructor_ValueColumn_IsNotNullable()
    {
        Expression<Func<GridRow, decimal>> selector = r => r.Amount;

        var column = new GridColumn<GridRow>("amount", selector, Loader);

        Assert.Equal(typeof(decimal), column.UnderlyingType);
        Assert.False(column.IsNullable);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void Constructor_BlankName_Throws(string name)
    {
        Expression<Func<GridRow, decimal>> selector = r => r.Amount;

        Assert.Throws<ArgumentException>(() => new GridColumn<GridRow>(name, selector, Loader));
    }

    [Fact]
    public void Constructor_NullSelectorOrLoader_Throws()
    {
        Expression<Func<GridRow, decimal>> selector = r => r.Amount;

        Assert.Throws<ArgumentNullException>(() => new GridColumn<GridRow>("amount", null!, Loader));
        Assert.Throws<ArgumentNullException>(() => new GridColumn<GridRow>("amount", selector, null!));
    }

    [Fact]
    public void Constructor_SelectorOfAnotherType_Throws()
    {
        Expression<Func<string, int>> selector = s => s.Length;

        var exception = Assert.Throws<ArgumentException>(() => new GridColumn<GridRow>("length", selector, Loader));

        Assert.Equal("selector", exception.ParamName);
    }

    [Fact]
    public void Constructor_SelectorWithTwoParameters_Throws()
    {
        Expression<Func<GridRow, GridRow, decimal>> selector = (a, b) => a.Amount + b.Amount;

        Assert.Throws<ArgumentException>(() => new GridColumn<GridRow>("sum", selector, Loader));
    }
}
