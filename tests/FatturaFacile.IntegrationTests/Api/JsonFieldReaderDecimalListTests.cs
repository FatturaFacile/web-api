// <copyright file="JsonFieldReaderDecimalListTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class JsonFieldReaderDecimalListTests
{
    [Fact]
    public void ReadDecimalList_WithAnErrorKey_ReportsTheItemsUnderTheKeyAndTheIndex()
    {
        var reader = new JsonFieldReader();
        var line = Json(/*lang=json,strict*/ """{ "discount_cascade": [10, "x", 5, true] }""");

        var list = reader.ReadDecimalList(line, "discount_cascade", "lines.2.discount_cascade");

        Assert.Equal([10m, 5m], list.Value);
        Assert.Equal(["lines.2.discount_cascade.1", "lines.2.discount_cascade.3"], reader.TypeErrors.Keys.Order(StringComparer.Ordinal));
        Assert.Equal(["The lines.2.discount cascade.1 field must be a number."], reader.TypeErrors["lines.2.discount_cascade.1"]);
    }

    [Fact]
    public void ReadDecimalList_WithAnErrorKey_ReportsANonArrayUnderTheKey()
    {
        var reader = new JsonFieldReader();

        var list = reader.ReadDecimalList(Json(/*lang=json,strict*/ """{ "discount_cascade": "10" }"""), "discount_cascade", "lines.0.discount_cascade");

        Assert.False(list.HasValue);
        Assert.Equal(["lines.0.discount_cascade"], reader.TypeErrors.Keys);
    }

    [Fact]
    public void ReadDecimalList_WithoutAnErrorKey_UsesTheFieldName()
    {
        var reader = new JsonFieldReader();

        var list = reader.ReadDecimalList(Json(/*lang=json,strict*/ """{ "steps": [1, null] }"""), "steps");

        Assert.Equal([1m], list.Value);
        Assert.Equal(["steps.1"], reader.TypeErrors.Keys);
    }

    [Fact]
    public void ReadDecimalList_WithAnErrorKey_KeepsAbsentAndNullAndGoodListsFree()
    {
        var reader = new JsonFieldReader();
        var body = Json(/*lang=json,strict*/ """{ "nothing": null, "ok": [1, "2.5", " 3 "] }""");

        var absent = reader.ReadDecimalList(body, "missing", "lines.0.missing");
        var nothing = reader.ReadDecimalList(body, "nothing", "lines.0.nothing");
        var ok = reader.ReadDecimalList(body, "ok", "lines.0.ok");

        Assert.False(absent.HasValue);
        Assert.True(nothing.HasValue);
        Assert.Null(nothing.Value);
        Assert.Equal([1m, 2.5m, 3m], ok.Value);
        Assert.Empty(reader.TypeErrors);
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);
}
