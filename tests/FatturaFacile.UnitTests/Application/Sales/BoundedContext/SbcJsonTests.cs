// <copyright file="SbcJsonTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Application.Sales.BoundedContext;

namespace FatturaFacile.UnitTests.Application.Sales.BoundedContext;

public sealed class SbcJsonTests
{
    [Fact]
    public void Raw_IsNullForAbsentOrNullStructures()
    {
        Assert.Null(SbcJson.Raw(null));
        Assert.Null(SbcJson.Raw(Parse("null")));
        Assert.Equal("[1,2]", SbcJson.Raw(Parse("[1,2]")));
    }

    [Fact]
    public void Items_EnumerateArraysAndObjectValues_AndNothingElse()
    {
        Assert.Equal(2, SbcJson.Items(Parse("[1,2]")).Count());
        Assert.Equal(2, SbcJson.Items(Parse("{\"a\":1,\"b\":2}")).Count());
        Assert.Empty(SbcJson.Items(Parse("\"text\"")));
        Assert.Empty(SbcJson.Items(Parse("5")));
    }

    [Fact]
    public void HasItems_RequiresANonEmptyStructure()
    {
        Assert.True(SbcJson.HasItems(Parse("[1]")));
        Assert.True(SbcJson.HasItems(Parse("{\"a\":1}")));
        Assert.False(SbcJson.HasItems(Parse("[]")));
        Assert.False(SbcJson.HasItems(Parse("3")));
        Assert.False(SbcJson.HasItems(null));
    }

    [Theory]
    [InlineData("{\"v\":4.5}", 4.5)]
    [InlineData("{\"v\":\"7.25\"}", 7.25)]
    [InlineData("{\"v\":true}", 1)]
    public void TryNumber_ReadsNumbersTextAndBooleansAsPhpDoes(string json, double expected) =>
        Assert.Equal((decimal)expected, SbcJson.TryNumber(Parse(json), "v"));

    [Theory]
    [InlineData("{\"v\":\"abc\"}")]
    [InlineData("{\"v\":null}")]
    [InlineData("{\"v\":false}")]
    [InlineData("{\"v\":[1]}")]
    [InlineData("{\"v\":{}}")]
    [InlineData("{\"other\":1}")]
    [InlineData("[1]")]
    public void TryNumber_IsNullWhenThereIsNoNumber(string json) => Assert.Null(SbcJson.TryNumber(Parse(json), "v"));

    [Fact]
    public void Number_UsesTheFallbackForAMissingValue()
    {
        Assert.Equal(9m, SbcJson.Number(Parse("{}"), "v", 9m));
        Assert.Equal(2m, SbcJson.Number(Parse("{\"v\":2}"), "v", 9m));
    }

    [Fact]
    public void Text_IsOnlyReadFromStrings()
    {
        Assert.Equal("x", SbcJson.Text(Parse("{\"t\":\"x\"}"), "t"));
        Assert.Null(SbcJson.Text(Parse("{\"t\":1}"), "t"));
        Assert.Null(SbcJson.Text(Parse("{}"), "t"));
        Assert.Null(SbcJson.Text(null, "t"));
        Assert.Null(SbcJson.Text(Parse("[]"), "t"));
    }

    [Fact]
    public void ArrayOf_BuildsAJsonArray()
    {
        var array = SbcJson.ArrayOf([JsonValue.Create(1), new JsonObject { ["a"] = 2 }]);

        Assert.Equal("[1,{\"a\":2}]", array.ToJsonString());
    }

    private static JsonElement Parse(string json) => JsonSerializer.Deserialize<JsonElement>(json);
}
