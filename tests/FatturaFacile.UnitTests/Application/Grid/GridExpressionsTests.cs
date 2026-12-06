// <copyright file="GridExpressionsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Grid;

public sealed class GridExpressionsTests
{
    [Fact]
    public void ApplyFilters_NullArguments_Throw()
    {
        var columns = GridRows.Columns();

        Assert.Throws<ArgumentNullException>(() => GridExpressions.ApplyFilters(null!, columns, GridRequest.Default));
        Assert.Throws<ArgumentNullException>(() => GridExpressions.ApplyFilters(GridRows.Query(), null!, GridRequest.Default));
        Assert.Throws<ArgumentNullException>(() => GridExpressions.ApplyFilters(GridRows.Query(), columns, null!));
    }

    [Fact]
    public void ApplyFilters_NoFilters_ReturnsAllRows() =>
        Assert.Equal(GridRows.All, GridExpressions.ApplyFilters(GridRows.Query(), GridRows.Columns(), GridRequest.Default));

    [Fact]
    public void ApplyFilters_EnumValues_AreConvertedAndDeduplicated()
    {
        var result = Filter(("status", ["active", "Closed", "bogus", "ACTIVE"]));

        Assert.Equal([GridRows.Beta, GridRows.Alpha, GridRows.Blank], result);
    }

    [Fact]
    public void ApplyFilters_TextValue_MatchesExactly() =>
        Assert.Equal([GridRows.Beta], Filter(("name", ["beta"])));

    [Fact]
    public void ApplyFilters_EmptyTokenOnText_MatchesNullAndEmpty() =>
        Assert.Equal([GridRows.Unnamed, GridRows.Blank], Filter(("name", [GridRequest.EmptyToken])));

    [Fact]
    public void ApplyFilters_ValueAndEmptyTokenOnText_MatchesEither() =>
        Assert.Equal([GridRows.Unnamed, GridRows.Alpha, GridRows.Blank], Filter(("name", ["alpha", GridRequest.EmptyToken])));

    [Fact]
    public void ApplyFilters_EmptyTokenOnNullableValue_MatchesNull() =>
        Assert.Equal([GridRows.Unnamed], Filter(("quantity", [GridRequest.EmptyToken])));

    [Fact]
    public void ApplyFilters_NullableValue_MatchesConvertedValue() =>
        Assert.Equal([GridRows.Beta, GridRows.Unnamed], Filter(("quantity", ["5", GridRequest.EmptyToken])));

    [Fact]
    public void ApplyFilters_EmptyTokenOnNonNullableValue_MatchesNothing() =>
        Assert.Empty(Filter(("amount", [GridRequest.EmptyToken])));

    [Fact]
    public void ApplyFilters_EmptyTokenOnNonNullableValueWithValue_MatchesValueOnly() =>
        Assert.Equal([GridRows.Unnamed, GridRows.Blank], Filter(("amount", ["5", GridRequest.EmptyToken])));

    [Fact]
    public void ApplyFilters_UnconvertibleValues_MatchNothing() =>
        Assert.Empty(Filter(("amount", ["abc"])));

    [Fact]
    public void ApplyFilters_UnknownColumn_IsIgnored() =>
        Assert.Equal(GridRows.All, Filter(("missing", ["x"])));

    [Fact]
    public void ApplyFilters_Like_IsCaseInsensitiveAndNullSafe()
    {
        var request = new GridRequest { Like = new Dictionary<string, string>(StringComparer.Ordinal) { ["name"] = "ALP" } };

        var result = GridExpressions.ApplyFilters(GridRows.Query(), GridRows.Columns(), request);

        Assert.Equal([GridRows.Alpha], result);
    }

    [Fact]
    public void ApplyFilters_LikeOnNonTextOrUnknownColumn_IsIgnored()
    {
        var request = new GridRequest
        {
            Like = new Dictionary<string, string>(StringComparer.Ordinal) { ["amount"] = "5", ["missing"] = "x" },
        };

        var result = GridExpressions.ApplyFilters(GridRows.Query(), GridRows.Columns(), request);

        Assert.Equal(GridRows.All, result);
    }

    [Fact]
    public void BuildValueFilter_NullArguments_Throw()
    {
        Assert.True(GridRows.Columns().TryGet("name", out var column));

        Assert.Throws<ArgumentNullException>(() => GridExpressions.BuildValueFilter<GridRow>(null!, ["x"]));
        Assert.Throws<ArgumentNullException>(() => GridExpressions.BuildValueFilter(column!, null!));
    }

    [Fact]
    public void BuildContainsFilter_InvalidArguments_Throw()
    {
        var columns = GridRows.Columns();
        Assert.True(columns.TryGet("name", out var text));
        Assert.True(columns.TryGet("amount", out var number));

        Assert.Throws<ArgumentNullException>(() => GridExpressions.BuildContainsFilter<GridRow>(null!, "x"));
        Assert.Throws<ArgumentNullException>(() => GridExpressions.BuildContainsFilter(text!, null!));
        Assert.Equal("column", Assert.Throws<ArgumentException>(() => GridExpressions.BuildContainsFilter(number!, "x")).ParamName);
    }

    [Fact]
    public void ApplyOrder_NullArguments_Throw()
    {
        var columns = GridRows.Columns();

        Assert.Throws<ArgumentNullException>(() => GridExpressions.ApplyOrder(null!, columns, GridRequest.Default));
        Assert.Throws<ArgumentNullException>(() => GridExpressions.ApplyOrder(GridRows.Query(), null!, GridRequest.Default));
        Assert.Throws<ArgumentNullException>(() => GridExpressions.ApplyOrder(GridRows.Query(), columns, null!));
    }

    [Fact]
    public void ApplyOrder_NoSortNorGroup_ReturnsSourceUnchanged()
    {
        var source = GridRows.Query();

        Assert.Same(source, GridExpressions.ApplyOrder(source, GridRows.Columns(), GridRequest.Default));
        Assert.Same(source, GridExpressions.ApplyOrder(source, GridRows.Columns(), new GridRequest { SortBy = "missing", GroupBy = "missing" }));
    }

    [Fact]
    public void ApplyOrder_AscendingValue_BreaksTiesById() =>
        Assert.Equal([GridRows.Blank, GridRows.Unnamed, GridRows.Beta, GridRows.Alpha], Order(new GridRequest { SortBy = "amount" }));

    [Fact]
    public void ApplyOrder_DescendingValue_BreaksTiesByAscendingId() =>
        Assert.Equal(
            [GridRows.Alpha, GridRows.Beta, GridRows.Blank, GridRows.Unnamed],
            Order(new GridRequest { SortBy = "amount", SortDirection = GridSortDirection.Descending }));

    [Fact]
    public void ApplyOrder_WithoutIdColumn_KeepsSourceOrderOnTies() =>
        Assert.Equal(
            [GridRows.Unnamed, GridRows.Blank, GridRows.Beta, GridRows.Alpha],
            Order(new GridRequest { SortBy = "amount" }, withId: false));

    [Fact]
    public void ApplyOrder_ById_DoesNotAddTieBreaker() =>
        Assert.Equal([GridRows.Blank, GridRows.Unnamed, GridRows.Beta, GridRows.Alpha], Order(new GridRequest { SortBy = "id" }));

    [Fact]
    public void ApplyOrder_NullableText_PutsNullsLast() =>
        Assert.Equal([GridRows.Blank, GridRows.Alpha, GridRows.Beta, GridRows.Unnamed], Order(new GridRequest { SortBy = "name" }));

    [Fact]
    public void ApplyOrder_NullableTextDescending_StillPutsNullsLast() =>
        Assert.Equal(
            [GridRows.Beta, GridRows.Alpha, GridRows.Blank, GridRows.Unnamed],
            Order(new GridRequest { SortBy = "name", SortDirection = GridSortDirection.Descending }));

    [Fact]
    public void ApplyOrder_GroupOnly_OrdersByGroupAscending() =>
        Assert.Equal([GridRows.Unnamed, GridRows.Beta, GridRows.Alpha, GridRows.Blank], Order(new GridRequest { GroupBy = "status" }));

    [Fact]
    public void ApplyOrder_GroupThenDescendingSort_OrdersWithinGroups() =>
        Assert.Equal(
            [GridRows.Unnamed, GridRows.Alpha, GridRows.Beta, GridRows.Blank],
            Order(new GridRequest { GroupBy = "status", SortBy = "amount", SortDirection = GridSortDirection.Descending }));

    [Fact]
    public void ApplyOrder_NullableGroupThenSort_OrdersNullGroupLast() =>
        Assert.Equal([GridRows.Alpha, GridRows.Blank, GridRows.Beta, GridRows.Unnamed], Order(new GridRequest { GroupBy = "quantity", SortBy = "name" }));

    [Fact]
    public void ApplyOrder_SortEqualsGroup_IgnoresSortDirection() =>
        Assert.Equal(
            [GridRows.Alpha, GridRows.Blank, GridRows.Beta, GridRows.Unnamed],
            Order(new GridRequest { GroupBy = "quantity", SortBy = "quantity", SortDirection = GridSortDirection.Descending }));

    private static List<GridRow> Filter((string Column, string[] Values) entry)
    {
        var request = new GridRequest
        {
            Filters = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { [entry.Column] = entry.Values },
        };
        return [.. GridExpressions.ApplyFilters(GridRows.Query(), GridRows.Columns(), request)];
    }

    private static List<GridRow> Order(GridRequest request, bool withId = true) =>
        [.. GridExpressions.ApplyOrder(GridRows.Query(), GridRows.Columns(withId), request)];
}
