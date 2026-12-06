// <copyright file="GridRequestTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;

namespace FatturaFacile.UnitTests.Application.Grid;

public sealed class GridRequestTests
{
    [Fact]
    public void Constructor_Defaults()
    {
        var request = new GridRequest();

        Assert.Equal(1, request.Page);
        Assert.Equal(GridRequest.DefaultPerPage, request.PerPage);
        Assert.Null(request.SortBy);
        Assert.Equal(GridSortDirection.Ascending, request.SortDirection);
        Assert.Empty(request.Filters);
        Assert.Empty(request.Like);
        Assert.Null(request.GroupBy);
        Assert.Null(request.ValuesColumn);
        Assert.False(request.ValuesFiltered);
        Assert.Equal(request.PerPage, GridRequest.Default.PerPage);
    }

    [Theory]
    [InlineData(0, 0, 1, GridRequest.DefaultPerPage)]
    [InlineData(-3, -1, 1, GridRequest.DefaultPerPage)]
    [InlineData(4, 500, 4, GridRequest.MaxPerPage)]
    [InlineData(2, 10, 2, 10)]
    public void Constructor_ClampsPageAndPerPage(int page, int perPage, int expectedPage, int expectedPerPage)
    {
        var request = new GridRequest(page, perPage);

        Assert.Equal(expectedPage, request.Page);
        Assert.Equal(expectedPerPage, request.PerPage);
    }

    [Fact]
    public void Parse_NullQuery_Throws() =>
        Assert.Throws<ArgumentNullException>(() => GridRequest.Parse(null!));

    [Fact]
    public void Parse_EmptyQuery_ReturnsDefaults()
    {
        var request = GridRequest.Parse(Query());

        Assert.Equal(1, request.Page);
        Assert.Equal(GridRequest.DefaultPerPage, request.PerPage);
        Assert.Null(request.SortBy);
        Assert.Equal(GridSortDirection.Ascending, request.SortDirection);
        Assert.Empty(request.Filters);
        Assert.Empty(request.Like);
        Assert.False(request.ValuesFiltered);
    }

    [Fact]
    public void Parse_PageAndPerPage_AreRead()
    {
        var request = GridRequest.Parse(Query(("page", ["1", "3"]), ("per_page", ["50"])));

        Assert.Equal(3, request.Page);
        Assert.Equal(50, request.PerPage);
    }

    [Theory]
    [InlineData("abc", "xyz", 1, GridRequest.DefaultPerPage)]
    [InlineData("0", "0", 1, GridRequest.DefaultPerPage)]
    [InlineData("-2", "-5", 1, GridRequest.DefaultPerPage)]
    [InlineData("2", "9999", 2, GridRequest.MaxPerPage)]
    public void Parse_InvalidOrOutOfRangeNumbers_AreClamped(string page, string perPage, int expectedPage, int expectedPerPage)
    {
        var request = GridRequest.Parse(Query(("page", [page]), ("per_page", [perPage])));

        Assert.Equal(expectedPage, request.Page);
        Assert.Equal(expectedPerPage, request.PerPage);
    }

    [Fact]
    public void Parse_ScalarWithoutValues_UsesFallback()
    {
        var request = GridRequest.Parse(Query(("page", []), ("per_page", [null])));

        Assert.Equal(1, request.Page);
        Assert.Equal(GridRequest.DefaultPerPage, request.PerPage);
    }

    [Theory]
    [InlineData(10, 10)]
    [InlineData(0, GridRequest.DefaultPerPage)]
    [InlineData(-1, GridRequest.DefaultPerPage)]
    [InlineData(1000, GridRequest.MaxPerPage)]
    public void Parse_CustomDefaultPerPage_IsUsedWhenMissing(int defaultPerPage, int expected) =>
        Assert.Equal(expected, GridRequest.Parse(Query(), defaultPerPage).PerPage);

    [Fact]
    public void Parse_CustomDefaultPerPage_IsUsedWhenInvalid() =>
        Assert.Equal(15, GridRequest.Parse(Query(("per_page", ["0"])), defaultPerPage: 15).PerPage);

    [Theory]
    [InlineData("desc", GridSortDirection.Descending)]
    [InlineData(" DESC ", GridSortDirection.Descending)]
    [InlineData("asc", GridSortDirection.Ascending)]
    [InlineData("other", GridSortDirection.Ascending)]
    public void Parse_SortDirection(string value, GridSortDirection expected) =>
        Assert.Equal(expected, GridRequest.Parse(Query(("sort_dir", [value]))).SortDirection);

    [Fact]
    public void Parse_ColumnParameters_AcceptOnlyValidColumnNames()
    {
        var valid = GridRequest.Parse(Query(("sort_by", ["legal_name"]), ("grid_group_by", ["company.code"]), ("grid_values", ["status"])));
        var invalid = GridRequest.Parse(Query(("sort_by", ["1abc"]), ("grid_group_by", ["a b"]), ("grid_values", ["x;drop"])));

        Assert.Equal("legal_name", valid.SortBy);
        Assert.Equal("company.code", valid.GroupBy);
        Assert.Equal("status", valid.ValuesColumn);
        Assert.Null(invalid.SortBy);
        Assert.Null(invalid.GroupBy);
        Assert.Null(invalid.ValuesColumn);
    }

    [Theory]
    [InlineData("filtered", true)]
    [InlineData("FILTERED", false)]
    [InlineData("all", false)]
    public void Parse_GridScope(string value, bool expected) =>
        Assert.Equal(expected, GridRequest.Parse(Query(("grid_scope", [value]))).ValuesFiltered);

    [Fact]
    public void Parse_Filters_AccumulateNonEmptyValuesPerColumn()
    {
        var request = GridRequest.Parse(Query(
            ("filter[status]", ["a", string.Empty, null, "b"]),
            ("filter[status][]", ["c"]),
            ("filter[name][in]", ["x"])));

        Assert.Equal(["a", "b", "c"], request.Filters["status"]);
        Assert.Equal(["x"], request.Filters["name"]);
    }

    [Fact]
    public void Parse_Filters_InvalidColumnOrEmptyValues_AreIgnored()
    {
        var request = GridRequest.Parse(Query(
            ("filter[1bad]", ["a"]),
            ("filter[empty]", [string.Empty, null]),
            ("filter[]", ["a"])));

        Assert.Empty(request.Filters);
    }

    [Fact]
    public void Parse_Like_KeepsLastTrimmedValue()
    {
        var request = GridRequest.Parse(Query(("filter_like[name]", ["first", "  acme  "])));

        Assert.Equal("acme", request.Like["name"]);
        Assert.Empty(request.Filters);
    }

    [Fact]
    public void Parse_Like_InvalidColumnOrEmptyText_IsIgnored()
    {
        var request = GridRequest.Parse(Query(
            ("filter_like[1bad]", ["x"]),
            ("filter_like[blank]", ["   "]),
            ("filter_like[nullish]", [null]),
            ("filter_like[none]", [])));

        Assert.Empty(request.Like);
    }

    [Theory]
    [InlineData("name", true)]
    [InlineData("_private", true)]
    [InlineData("a.b.c.d", true)]
    [InlineData("a.b.c.d.e", false)]
    [InlineData("9name", false)]
    [InlineData("na-me", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void IsColumnName_ValidatesPattern(string? value, bool expected) =>
        Assert.Equal(expected, GridRequest.IsColumnName(value));

    [Fact]
    public void Columns_ListsDistinctReferencedColumns()
    {
        var request = GridRequest.Parse(Query(
            ("filter[status]", ["a"]),
            ("filter_like[name]", ["x"]),
            ("sort_by", ["name"]),
            ("grid_group_by", ["company"])));

        Assert.Equal(["status", "name", "company"], request.Columns());
    }

    [Fact]
    public void Columns_WithoutSortOrGroup_ListsFiltersOnly() =>
        Assert.Empty(new GridRequest().Columns());

    private static List<KeyValuePair<string, IReadOnlyList<string?>>> Query(params (string Key, string?[] Values)[] pairs) =>
        [.. pairs.Select(p => new KeyValuePair<string, IReadOnlyList<string?>>(p.Key, p.Values))];
}
