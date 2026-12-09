// <copyright file="DecimalMapJsonFieldReaderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class DecimalMapJsonFieldReaderTests
{
    [Fact]
    public void ReadDecimalMap_ParsesObjectsInOrderWithNumbersAndNumericStrings()
    {
        var reader = new JsonFieldReader();
        var body = Json(/*lang=json,strict*/ """{ "lines": { "b": 1, "a": "2.5", "c": " 3 " } }""");

        var lines = reader.ReadDecimalMap(body, "lines");

        Assert.True(lines.HasValue);
        Assert.Equal(["b", "a", "c"], lines.Value!.Keys);
        Assert.Equal([1m, 2.5m, 3m], lines.Value.Values);
        Assert.Empty(reader.TypeErrors);
    }

    [Fact]
    public void ReadDecimalMap_ReadsAnArrayAsAMapKeyedByPosition()
    {
        var reader = new JsonFieldReader();

        var lines = reader.ReadDecimalMap(Json(/*lang=json,strict*/ """{ "lines": [4, "5"] }"""), "lines");
        var empty = reader.ReadDecimalMap(Json(/*lang=json,strict*/ """{ "lines": [] }"""), "lines");

        Assert.Equal(["0", "1"], lines.Value!.Keys);
        Assert.Equal([4m, 5m], lines.Value.Values);
        Assert.Empty(empty.Value!);
    }

    [Fact]
    public void ReadDecimalMap_KeepsAbsentAndNullAndFlagsTheRest()
    {
        var reader = new JsonFieldReader();
        var body = Json(/*lang=json,strict*/ """{ "nothing": null, "text": "x", "bad": { "a": "x", "b": true, "c": null, "d": 1 }, "badList": [1, "x"] }""");

        var absent = reader.ReadDecimalMap(body, "missing");
        var nothing = reader.ReadDecimalMap(body, "nothing");
        var text = reader.ReadDecimalMap(body, "text");
        var bad = reader.ReadDecimalMap(body, "bad");
        var badList = reader.ReadDecimalMap(body, "badList");

        Assert.False(absent.HasValue);
        Assert.True(nothing.HasValue);
        Assert.Null(nothing.Value);
        Assert.False(text.HasValue);
        Assert.Equal(["d"], bad.Value!.Keys);
        Assert.Equal(["0"], badList.Value!.Keys);
        Assert.Contains("text", reader.TypeErrors.Keys);
        Assert.Contains("bad.a", reader.TypeErrors.Keys);
        Assert.Contains("bad.b", reader.TypeErrors.Keys);
        Assert.Contains("bad.c", reader.TypeErrors.Keys);
        Assert.DoesNotContain("bad.d", reader.TypeErrors.Keys);
        Assert.Contains("badList.1", reader.TypeErrors.Keys);
        Assert.Throws<ArgumentNullException>(() => reader.ReadDecimalMap(body, null!));
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);
}
