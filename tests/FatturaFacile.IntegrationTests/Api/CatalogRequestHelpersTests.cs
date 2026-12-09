// <copyright file="CatalogRequestHelpersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class CatalogRequestHelpersTests
{
    [Theory]
    [InlineData("1")]
    [InlineData("true")]
    [InlineData("TRUE")]
    [InlineData("True")]
    [InlineData("on")]
    [InlineData("ON")]
    [InlineData("yes")]
    [InlineData("Yes")]
    [InlineData(" yes ")]
    public void QueryFlags_Parse_TruthyValuesAreTrue(string value) =>
        Assert.True(QueryFlags.Parse(value));

    [Theory]
    [InlineData("0")]
    [InlineData("false")]
    [InlineData("off")]
    [InlineData("no")]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData("maybe")]
    [InlineData("2")]
    [InlineData("truee")]
    public void QueryFlags_Parse_AnyOtherValueIsFalse(string value) =>
        Assert.False(QueryFlags.Parse(value));

    [Fact]
    public void QueryFlags_Parse_AMissingParameterIsNull() =>
        Assert.Null(QueryFlags.Parse(null));

    [Fact]
    public void Select_MapsTheElementsWithTheirIndex()
    {
        var reader = new JsonFieldReader();
        var array = reader.ReadArray(Json(/*lang=json,strict*/ """{ "items": [10, 20, 30] }"""), "items");

        var mapped = array.Select((element, index) => element.GetInt32() * (index + 1));

        Assert.Equal([10, 40, 90], mapped.Value!);
    }

    [Fact]
    public void Select_KeepsAnAbsentArrayAbsentAndANullArrayNull()
    {
        var reader = new JsonFieldReader();
        var body = Json(/*lang=json,strict*/ """{ "none": null, "empty": [] }""");

        var absent = reader.ReadArray(body, "missing").Select((element, _) => element.GetRawText());
        var none = reader.ReadArray(body, "none").Select((element, _) => element.GetRawText());
        var empty = reader.ReadArray(body, "empty").Select((element, _) => element.GetRawText());

        Assert.False(absent.HasValue);
        Assert.True(none.HasValue);
        Assert.Null(none.Value);
        Assert.True(empty.HasValue);
        Assert.Empty(empty.Value!);
    }

    [Fact]
    public void Select_RejectsANullSelector()
    {
        var array = new Optional<IReadOnlyList<JsonElement>?>([]);

        Assert.Throws<ArgumentNullException>(() => array.Select<int>(null!));
    }

    [Fact]
    public void ToJsonObject_ExposesTheQueryStringAsStrings_LastValueWins()
    {
        var query = new QueryCollection(new Dictionary<string, StringValues>(StringComparer.Ordinal)
        {
            ["amount"] = "12.5",
            ["date"] = new StringValues(["2026-01-01", "2026-02-02"]),
            ["flag"] = string.Empty,
        });

        var json = query.ToJsonObject();

        Assert.Equal(JsonValueKind.Object, json.ValueKind);
        Assert.Equal("12.5", json.GetProperty("amount").GetString());
        Assert.Equal("2026-02-02", json.GetProperty("date").GetString());
        Assert.Equal(string.Empty, json.GetProperty("flag").GetString());
        Assert.Equal(3, json.EnumerateObject().Count());
    }

    [Fact]
    public void ToJsonObject_ProducesAnObjectTheReadersUnderstand()
    {
        var query = new QueryCollection(new Dictionary<string, StringValues>(StringComparer.Ordinal)
        {
            ["amount"] = "100.50",
            ["date"] = "2026-03-01",
            ["quantity"] = "abc",
        });
        var reader = new JsonFieldReader();
        var json = query.ToJsonObject();

        var amount = reader.ReadDecimal(json, "amount");
        var date = reader.ReadDate(json, "date");
        var quantity = reader.ReadDecimal(json, "quantity");
        var absent = reader.ReadGuid(json, "product_id");

        Assert.Equal(100.50m, amount.Value);
        Assert.Equal(new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc), date.Value);
        Assert.False(quantity.HasValue);
        Assert.False(absent.HasValue);
        Assert.Equal(["quantity"], reader.TypeErrors.Keys);
    }

    [Fact]
    public void ToJsonObject_OfAnEmptyQueryIsAnEmptyObject_AndRejectsNull()
    {
        var json = new QueryCollection().ToJsonObject();

        Assert.Equal(JsonValueKind.Object, json.ValueKind);
        Assert.Empty(json.EnumerateObject());
        Assert.Throws<ArgumentNullException>(() => JsonOptionalExtensions.ToJsonObject(null!));
    }

    [Fact]
    public void GridRequestReader_Read_UsesTheDefaultPageSizeOfTheCaller()
    {
        var empty = new QueryCollection();

        Assert.Equal(GridRequest.DefaultPerPage, GridRequestReader.Read(empty).PerPage);
        Assert.Equal(15, GridRequestReader.Read(empty, defaultPerPage: 15).PerPage);
        Assert.Equal(1, GridRequestReader.Read(empty, defaultPerPage: 15).Page);
    }

    [Theory]
    [InlineData("per_page", "0", 15)]
    [InlineData("per_page", "-3", 15)]
    [InlineData("per_page", "abc", 15)]
    [InlineData("per_page", "7", 7)]
    [InlineData("per_page", "1000", GridRequest.MaxPerPage)]
    public void GridRequestReader_Read_AnInvalidPageSizeFallsBackToTheCallerDefault(string key, string value, int expected)
    {
        var query = new QueryCollection(new Dictionary<string, StringValues>(StringComparer.Ordinal) { [key] = value });

        var request = GridRequestReader.Read(query, defaultPerPage: 15);

        Assert.Equal(expected, request.PerPage);
    }

    [Fact]
    public void GridRequestReader_Read_ParsesPagingSortingAndFilters()
    {
        var query = new QueryCollection(new Dictionary<string, StringValues>(StringComparer.Ordinal)
        {
            ["page"] = "3",
            ["per_page"] = "20",
            ["sort_by"] = "code",
            ["sort_dir"] = "DESC",
            ["filter[level][]"] = new StringValues(["HS6", "CN8"]),
            ["filter_like[code]"] = "85",
            ["grid_values"] = "level",
            ["grid_scope"] = "filtered",
            ["search"] = "ignored",
        });

        var request = GridRequestReader.Read(query, defaultPerPage: 15);

        Assert.Equal(3, request.Page);
        Assert.Equal(20, request.PerPage);
        Assert.Equal("code", request.SortBy);
        Assert.Equal(GridSortDirection.Descending, request.SortDirection);
        Assert.Equal(["HS6", "CN8"], request.Filters["level"]);
        Assert.Equal("85", request.Like["code"]);
        Assert.Equal("level", request.ValuesColumn);
        Assert.True(request.ValuesFiltered);
    }

    [Fact]
    public void GridRequestReader_Read_RejectsANullQuery() =>
        Assert.Throws<ArgumentNullException>(() => GridRequestReader.Read(null!, defaultPerPage: 15));

    private static JsonElement Json(string text) => JsonElement.Parse(text);
}
