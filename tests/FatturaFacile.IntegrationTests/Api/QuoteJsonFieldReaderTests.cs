// <copyright file="QuoteJsonFieldReaderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class QuoteJsonFieldReaderTests
{
    [Fact]
    public void ReadStructure_KeepsObjectsAndArraysAndNullsAndFlagsScalars()
    {
        var reader = new JsonFieldReader();
        var body = Json(/*lang=json,strict*/ """{ "obj": { "a": 1 }, "arr": [1], "nothing": null, "scalar": 5 }""");

        var obj = reader.ReadStructure(body, "obj");
        var arr = reader.ReadStructure(body, "arr");
        var nothing = reader.ReadStructure(body, "nothing");
        var absent = reader.ReadStructure(body, "missing");
        var scalar = reader.ReadStructure(body, "scalar");
        var keyed = reader.ReadStructure(body, "scalar", "items.0.configuration_snapshot");

        Assert.Equal(1, obj.Value!.Value.GetProperty("a").GetInt32());
        Assert.Equal(JsonValueKind.Array, arr.Value!.Value.ValueKind);
        Assert.True(nothing.HasValue);
        Assert.Null(nothing.Value);
        Assert.False(absent.HasValue);
        Assert.False(scalar.HasValue);
        Assert.False(keyed.HasValue);
        Assert.Contains("scalar", reader.TypeErrors.Keys);
        Assert.Contains("items.0.configuration_snapshot", reader.TypeErrors.Keys);
        Assert.Throws<ArgumentNullException>(() => reader.ReadStructure(body, null!));
    }

    [Fact]
    public void ReadDecimalList_ParsesNumbersAndNumericStringsAndFlagsTheRest()
    {
        var reader = new JsonFieldReader();
        var body = Json(/*lang=json,strict*/ """{ "ok": [1, "2.5", " 3 "], "bad": [1, "x", true, null], "nothing": null, "text": "x" }""");

        var ok = reader.ReadDecimalList(body, "ok");
        var absent = reader.ReadDecimalList(body, "missing");
        var nothing = reader.ReadDecimalList(body, "nothing");
        var bad = reader.ReadDecimalList(body, "bad");
        var notArray = reader.ReadDecimalList(body, "text");

        Assert.Equal([1m, 2.5m, 3m], ok.Value);
        Assert.False(absent.HasValue);
        Assert.True(nothing.HasValue);
        Assert.Null(nothing.Value);
        Assert.Equal(["bad.1", "bad.2", "bad.3", "text"], reader.TypeErrors.Keys.Order(StringComparer.Ordinal));
        Assert.False(notArray.HasValue);
        Assert.NotNull(bad.Value);
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);
}
