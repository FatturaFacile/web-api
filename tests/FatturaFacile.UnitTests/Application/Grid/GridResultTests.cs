// <copyright file="GridResultTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;

namespace FatturaFacile.UnitTests.Application.Grid;

public sealed class GridResultTests
{
    [Fact]
    public void FromPage_WrapsPage()
    {
        var page = new GridPagedResult<int>([1], 1, 1, 10);

        var result = GridResult.FromPage(page);

        Assert.Same(page, result.Page);
        Assert.Null(result.Values);
        Assert.False(result.IsValues);
    }

    [Fact]
    public void FromValues_WrapsValues()
    {
        var values = new GridValuesResult("name", [], Truncated: false);

        var result = GridResult.FromValues<int>(values);

        Assert.Null(result.Page);
        Assert.Same(values, result.Values);
        Assert.True(result.IsValues);
    }

    [Fact]
    public void Factories_NullArguments_Throw()
    {
        Assert.Throws<ArgumentNullException>(() => GridResult.FromPage<int>(null!));
        Assert.Throws<ArgumentNullException>(() => GridResult.FromValues<int>(null!));
    }
}
