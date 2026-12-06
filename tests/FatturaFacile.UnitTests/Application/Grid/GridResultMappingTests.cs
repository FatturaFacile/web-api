// <copyright file="GridResultMappingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;

namespace FatturaFacile.UnitTests.Application.Grid;

public sealed class GridResultMappingTests
{
    [Fact]
    public void Map_Page_MapsTheRowsAndKeepsThePaging()
    {
        var result = GridResult.FromPage(new GridPagedResult<int>([1, 2, 3], 23, 2, 10));

        var mapped = result.Map(n => "n" + n.ToString(System.Globalization.CultureInfo.InvariantCulture));

        Assert.NotNull(mapped.Page);
        Assert.Equal(["n1", "n2", "n3"], mapped.Page.Items);
        Assert.Equal(23, mapped.Page.Total);
        Assert.Equal(2, mapped.Page.CurrentPage);
        Assert.Equal(10, mapped.Page.PerPage);
        Assert.Null(mapped.Values);
    }

    [Fact]
    public void Map_Values_ReturnsTheValuesUnchanged()
    {
        var values = new GridValuesResult("code", [new GridValue("A", 2)], Truncated: true);
        var result = GridResult.FromValues<int>(values);

        var mapped = result.Map(n => n.ToString(System.Globalization.CultureInfo.InvariantCulture));

        Assert.Null(mapped.Page);
        Assert.Same(values, mapped.Values);
    }

    [Fact]
    public void Map_NullArguments_Throw()
    {
        var result = GridResult.FromPage(new GridPagedResult<int>([], 0, 1, 10));

        Assert.Throws<ArgumentNullException>(() => GridResultMapping.Map<int, int>(null!, n => n));
        Assert.Throws<ArgumentNullException>(() => result.Map<int, int>(null!));
    }
}
