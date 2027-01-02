// <copyright file="BiViewQueryTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.BusinessIntelligence;
using FatturaFacile.Application.BusinessIntelligence;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class BiViewQueryTests
{
    [Fact]
    public void Read_WithoutChoicesHasNoFiltersAndNoSteps()
    {
        var view = BiViewQuery.Read(Query(("page", "2"), ("period[other]", "x")));

        Assert.Null(view.Filters);
        Assert.Empty(view.Drill);
    }

    [Fact]
    public void Read_GathersThePeriodTheFiltersAndTheDrillSteps()
    {
        var view = BiViewQuery.Read(Query(
            ("period[from]", "2031-01-01"),
            ("period[to]", "2031-12-31"),
            ("filters[0][field]", "status"),
            ("filters[0][operator]", "in"),
            ("filters[0][value]", "open,paid"),
            ("filters[1][value][1]", "b"),
            ("filters[1][value][0]", "a"),
            ("filters[1][value][2]", "c"),
            ("filters[1][field]", "region"),
            ("filters[2][operator]", "eq"),
            ("filters[2][value]", "x,y"),
            ("filters[3][operator]", "between"),
            ("filters[4][value]", "solo"),
            ("drill[0][dimension]", "year"),
            ("drill[0][value]", "2031"),
            ("drill[1][value]", "north"),
            ("drill[1][dimension]", "area")));

        var filters = view.Filters!.Value.GetProperty("filters");
        Assert.Equal("2031-01-01", view.Filters.Value.GetProperty("period").GetProperty("from").GetString());
        Assert.Equal(["open", "paid"], filters[0].GetProperty("value").EnumerateArray().Select(x => x.GetString()));
        Assert.Equal(["a", "b", "c"], filters[1].GetProperty("value").EnumerateArray().Select(x => x.GetString()));
        Assert.Equal("x,y", filters[2].GetProperty("value").GetString());
        Assert.False(filters[3].TryGetProperty("value", out _));
        Assert.Equal("solo", filters[4].GetProperty("value").GetString());
        Assert.Equal([new BiDrillStep("year", "2031"), new BiDrillStep("area", "north")], view.Drill);
    }

    [Fact]
    public void Read_AnEmptyListItemAndAKeyWithoutValuesReadAsEmpty()
    {
        var query = new QueryCollection(new Dictionary<string, StringValues>(StringComparer.Ordinal)
        {
            ["filters[0][value][0]"] = StringValues.Empty,
            ["filters[1][field]"] = StringValues.Empty,
        });

        var filters = BiViewQuery.Read(query).Filters!.Value.GetProperty("filters");

        Assert.Equal(string.Empty, filters[0].GetProperty("value")[0].GetString());
        Assert.Equal(System.Text.Json.JsonValueKind.Null, filters[1].GetProperty("field").ValueKind);
    }

    private static QueryCollection Query(params (string Key, string Value)[] pairs) =>
        new(pairs.ToDictionary(p => p.Key, p => new StringValues(p.Value), StringComparer.Ordinal));
}
