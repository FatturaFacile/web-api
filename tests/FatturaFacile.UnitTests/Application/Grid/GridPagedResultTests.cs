// <copyright file="GridPagedResultTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;

namespace FatturaFacile.UnitTests.Application.Grid;

public sealed class GridPagedResultTests
{
    [Fact]
    public void Constructor_MiddlePage_ComputesRange()
    {
        var items = Enumerable.Range(26, 25).ToList();

        var page = new GridPagedResult<int>(items, total: 51, currentPage: 2, perPage: 25);

        Assert.Same(items, page.Items);
        Assert.Equal(51, page.Total);
        Assert.Equal(2, page.CurrentPage);
        Assert.Equal(25, page.PerPage);
        Assert.Equal(3, page.LastPage);
        Assert.Equal(26, page.From);
        Assert.Equal(50, page.To);
    }

    [Fact]
    public void Constructor_EmptyPage_HasNoRangeAndOneLastPage()
    {
        var page = new GridPagedResult<int>([], total: 0, currentPage: 1, perPage: 25);

        Assert.Equal(1, page.LastPage);
        Assert.Null(page.From);
        Assert.Null(page.To);
    }

    [Fact]
    public void Constructor_InvalidArguments_Throw()
    {
        Assert.Throws<ArgumentNullException>(() => new GridPagedResult<int>(null!, 0, 1, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GridPagedResult<int>([], -1, 1, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GridPagedResult<int>([], 0, 0, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GridPagedResult<int>([], 0, 1, 0));
    }

    [Fact]
    public void ToMeta_ExposesSnakeCasePaginationKeys()
    {
        var meta = new GridPagedResult<string>(["a"], total: 3, currentPage: 3, perPage: 1).ToMeta();

        Assert.Equal(3, meta["current_page"]);
        Assert.Equal(3, meta["from"]);
        Assert.Equal(3, meta["last_page"]);
        Assert.Equal(1, meta["per_page"]);
        Assert.Equal(3, meta["to"]);
        Assert.Equal(3, meta["total"]);
        Assert.Equal(6, meta.Count);
    }
}
