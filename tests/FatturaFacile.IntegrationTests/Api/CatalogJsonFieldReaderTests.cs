// <copyright file="CatalogJsonFieldReaderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class CatalogJsonFieldReaderTests
{
    [Fact]
    public void ReadArray_ReturnsDetachedElements_AndDistinguishesAbsentNullAndWrongTypes()
    {
        var reader = new JsonFieldReader();
        var body = Json(/*lang=json,strict*/ """{ "list": [1, "two", { "three": 3 }], "empty": [], "none": null, "text": "x", "map": { "a": 1 } }""");

        var list = reader.ReadArray(body, "list");
        var empty = reader.ReadArray(body, "empty");
        var none = reader.ReadArray(body, "none");
        var absent = reader.ReadArray(body, "missing");
        var text = reader.ReadArray(body, "text");
        var map = reader.ReadArray(body, "map", "custom.key");

        Assert.Equal(3, list.Value!.Count);
        Assert.Equal(1, list.Value[0].GetInt32());
        Assert.Equal("two", list.Value[1].GetString());
        Assert.Equal(3, list.Value[2].GetProperty("three").GetInt32());
        Assert.True(empty.HasValue);
        Assert.Empty(empty.Value!);
        Assert.True(none.HasValue);
        Assert.Null(none.Value);
        Assert.False(absent.HasValue);
        Assert.False(text.HasValue);
        Assert.False(map.HasValue);
        Assert.Equal(["custom.key", "text"], reader.TypeErrors.Keys.Order(StringComparer.Ordinal));
        Assert.Equal("The text field must be an array.", reader.TypeErrors["text"].Single());
        Assert.Equal("The custom.key field must be an array.", reader.TypeErrors["custom.key"].Single());
    }

    [Fact]
    public void ReadArray_OfAnythingButAnObject_HasNoFields_AndRejectsANullName()
    {
        var reader = new JsonFieldReader();

        Assert.False(reader.ReadArray(Json("[1]"), "a").HasValue);
        Assert.False(reader.ReadArray(Json("\"x\""), "a").HasValue);
        Assert.Empty(reader.TypeErrors);
        Assert.Throws<ArgumentNullException>(() => reader.ReadArray(Json("{}"), null!));
    }

    [Fact]
    public void ReadStringList_TrimsTheItems_AndReportsTheItemsOfAnotherType()
    {
        var reader = new JsonFieldReader();
        var body = Json(/*lang=json,strict*/ """{ "codes": [" CH ", "IT", 5, null, { }], "none": null, "text": "x", "clean": [] }""");

        var codes = reader.ReadStringList(body, "codes");
        var none = reader.ReadStringList(body, "none");
        var absent = reader.ReadStringList(body, "missing");
        var text = reader.ReadStringList(body, "text");
        var clean = reader.ReadStringList(body, "clean");

        Assert.Equal(["CH", "IT"], codes.Value!);
        Assert.True(none.HasValue);
        Assert.Null(none.Value);
        Assert.False(absent.HasValue);
        Assert.False(text.HasValue);
        Assert.Empty(clean.Value!);
        Assert.Equal(["codes.2", "codes.3", "codes.4", "text"], reader.TypeErrors.Keys.Order(StringComparer.Ordinal));
        Assert.Equal("The codes.2 field must be a string.", reader.TypeErrors["codes.2"].Single());
        Assert.Equal("The text field must be an array.", reader.TypeErrors["text"].Single());
    }

    [Fact]
    public void ReadStringList_UsesTheLabelOfUnderscoredNames()
    {
        var reader = new JsonFieldReader();

        _ = reader.ReadStringList(Json(/*lang=json,strict*/ """{ "partner_countries": [1] }"""), "partner_countries");

        Assert.Equal("The partner countries.0 field must be a string.", reader.TypeErrors["partner_countries.0"].Single());
    }

    [Fact]
    public void ReadStringMap_KeepsStringsAndNulls_AndReportsOtherValues()
    {
        var reader = new JsonFieldReader();
        var body = Json(/*lang=json,strict*/ """{ "name": { "it": " Accordo ", "en": null, "de": 5, "fr": [], "es": true }, "none": null, "list": ["x"], "empty": {} }""");

        var name = reader.ReadStringMap(body, "name");
        var none = reader.ReadStringMap(body, "none");
        var absent = reader.ReadStringMap(body, "missing");
        var list = reader.ReadStringMap(body, "list");
        var empty = reader.ReadStringMap(body, "empty");

        Assert.Equal(2, name.Value!.Count);
        Assert.Equal(" Accordo ", name.Value["it"]);
        Assert.Null(name.Value["en"]);
        Assert.True(none.HasValue);
        Assert.Null(none.Value);
        Assert.False(absent.HasValue);
        Assert.False(list.HasValue);
        Assert.Empty(empty.Value!);
        Assert.Equal(["list", "name.de", "name.es", "name.fr"], reader.TypeErrors.Keys.Order(StringComparer.Ordinal));
        Assert.Equal("The name.de field must be a string.", reader.TypeErrors["name.de"].Single());
    }

    [Fact]
    public void ReadDateOnly_AcceptsOnlyTheExactFormat()
    {
        var reader = new JsonFieldReader();
        var body = Json(/*lang=json,strict*/ """{ "ok": "2026-03-01", "leap": "2028-02-29", "padded": "2026-3-1", "impossible": "2026-02-30", "iso": "2026-03-01T00:00:00Z", "slash": "01/03/2026", "number": 20260301, "blank": "  ", "none": null }""");

        var ok = reader.ReadDateOnly(body, "ok");
        var leap = reader.ReadDateOnly(body, "leap");
        var blank = reader.ReadDateOnly(body, "blank");
        var none = reader.ReadDateOnly(body, "none");
        var absent = reader.ReadDateOnly(body, "missing");
        var invalid = new[] { "padded", "impossible", "iso", "slash", "number" }.Select(name => reader.ReadDateOnly(body, name, "dates." + name)).ToArray();

        Assert.Equal(new DateOnly(2026, 3, 1), ok.Value);
        Assert.Equal(new DateOnly(2028, 2, 29), leap.Value);
        Assert.True(blank.HasValue);
        Assert.Null(blank.Value);
        Assert.True(none.HasValue);
        Assert.Null(none.Value);
        Assert.False(absent.HasValue);
        Assert.All(invalid, optional => Assert.False(optional.HasValue));
        Assert.Equal(["dates.impossible", "dates.iso", "dates.number", "dates.padded", "dates.slash"], reader.TypeErrors.Keys.Order(StringComparer.Ordinal));
        Assert.Equal("The dates.padded field must match the format Y-m-d.", reader.TypeErrors["dates.padded"].Single());
        Assert.Throws<ArgumentNullException>(() => reader.ReadDateOnly(body, null!));
    }

    [Fact]
    public void ReadDateOnly_UsesTheLabelOfUnderscoredNames()
    {
        var reader = new JsonFieldReader();

        _ = reader.ReadDateOnly(Json(/*lang=json,strict*/ """{ "valid_from": "x" }"""), "valid_from");

        Assert.Equal("The valid from field must match the format Y-m-d.", reader.TypeErrors["valid_from"].Single());
    }

    [Theory]
    [InlineData(/*lang=json,strict*/ """{ "v": 12 }""", "12")]
    [InlineData(/*lang=json,strict*/ """{ "v": 12.5 }""", "12.5")]
    [InlineData(/*lang=json,strict*/ """{ "v": -0.25 }""", "-0.25")]
    [InlineData(/*lang=json,strict*/ """{ "v": "7.125" }""", "7.125")]
    [InlineData(/*lang=json,strict*/ """{ "v": " 3 " }""", "3")]
    [InlineData(/*lang=json,strict*/ """{ "v": "1e2" }""", "100")]
    [InlineData(/*lang=json,strict*/ """{ "v": 1E2 }""", "100")]
    public void ReadDecimal_AcceptsNumbersAndNumericStrings(string json, string expected)
    {
        var reader = new JsonFieldReader();

        var value = reader.ReadDecimal(Json(json), "v");

        Assert.Equal(decimal.Parse(expected, CultureInfo.InvariantCulture), value.Value);
        Assert.Empty(reader.TypeErrors);
    }

    [Theory]
    [InlineData(/*lang=json,strict*/ """{ "v": "abc" }""")]
    [InlineData(/*lang=json,strict*/ """{ "v": "1,5" }""")]
    [InlineData(/*lang=json,strict*/ """{ "v": true }""")]
    [InlineData(/*lang=json,strict*/ """{ "v": { } }""")]
    [InlineData(/*lang=json,strict*/ """{ "v": [1] }""")]
    [InlineData(/*lang=json,strict*/ """{ "v": 1e40 }""")]
    public void ReadDecimal_ReportsAnythingElse(string json)
    {
        var reader = new JsonFieldReader();

        var value = reader.ReadDecimal(Json(json), "v", "items.0.price");

        Assert.False(value.HasValue);
        Assert.Equal("The items.0.price field must be a number.", reader.TypeErrors["items.0.price"].Single());
    }

    [Fact]
    public void ReadDecimal_DistinguishesAbsentNullAndBlank()
    {
        var reader = new JsonFieldReader();
        var body = Json(/*lang=json,strict*/ """{ "none": null, "blank": " " }""");

        Assert.False(reader.ReadDecimal(body, "missing").HasValue);
        Assert.True(reader.ReadDecimal(body, "none").HasValue);
        Assert.Null(reader.ReadDecimal(body, "none").Value);
        Assert.Null(reader.ReadDecimal(body, "blank").Value);
        Assert.False(reader.ReadDecimal(Json("[1]"), "v").HasValue);
        Assert.Empty(reader.TypeErrors);
        Assert.Throws<ArgumentNullException>(() => reader.ReadDecimal(body, null!));
    }

    [Theory]
    [InlineData(/*lang=json,strict*/ """{ "v": 12 }""", 12)]
    [InlineData(/*lang=json,strict*/ """{ "v": 0 }""", 0)]
    [InlineData(/*lang=json,strict*/ """{ "v": -4 }""", -4)]
    [InlineData(/*lang=json,strict*/ """{ "v": "7" }""", 7)]
    [InlineData(/*lang=json,strict*/ """{ "v": " -3 " }""", -3)]
    [InlineData(/*lang=json,strict*/ """{ "v": "+5" }""", 5)]
    public void ReadInt_AcceptsWholeNumbersAndDigitStrings(string json, int expected)
    {
        var reader = new JsonFieldReader();

        var value = reader.ReadInt(Json(json), "v");

        Assert.Equal(expected, value.Value);
        Assert.Empty(reader.TypeErrors);
    }

    [Theory]
    [InlineData(/*lang=json,strict*/ """{ "v": 5.5 }""")]
    [InlineData(/*lang=json,strict*/ """{ "v": "5.5" }""")]
    [InlineData(/*lang=json,strict*/ """{ "v": "1e2" }""")]
    [InlineData(/*lang=json,strict*/ """{ "v": 3000000000 }""")]
    [InlineData(/*lang=json,strict*/ """{ "v": "abc" }""")]
    [InlineData(/*lang=json,strict*/ """{ "v": true }""")]
    [InlineData(/*lang=json,strict*/ """{ "v": { } }""")]
    public void ReadInt_ReportsAnythingElse(string json)
    {
        var reader = new JsonFieldReader();

        var value = reader.ReadInt(Json(json), "v", "installments.2.days");

        Assert.False(value.HasValue);
        Assert.Equal("The installments.2.days field must be an integer.", reader.TypeErrors["installments.2.days"].Single());
    }

    [Fact]
    public void ReadInt_DistinguishesAbsentNullAndBlank()
    {
        var reader = new JsonFieldReader();
        var body = Json(/*lang=json,strict*/ """{ "none": null, "blank": "" }""");

        Assert.False(reader.ReadInt(body, "missing").HasValue);
        Assert.True(reader.ReadInt(body, "none").HasValue);
        Assert.Null(reader.ReadInt(body, "none").Value);
        Assert.Null(reader.ReadInt(body, "blank").Value);
        Assert.False(reader.ReadInt(Json("5"), "v").HasValue);
        Assert.Empty(reader.TypeErrors);
        Assert.Throws<ArgumentNullException>(() => reader.ReadInt(body, null!));
    }

    [Fact]
    public void NestedReaders_ReportUnderTheErrorKeyOfTheItem()
    {
        var reader = new JsonFieldReader();
        var item = Json(/*lang=json,strict*/ """{ "price": "x", "days": 1.5, "product_id": "nope", "type": 5, "valid_from": "x", "paid": "maybe" }""");

        _ = reader.ReadDecimal(item, "price", "items.1.price");
        _ = reader.ReadInt(item, "days", "items.1.days");
        _ = reader.ReadGuid(item, "product_id", "items.1.product_id");
        _ = reader.ReadString(item, "type", "items.1.type");
        _ = reader.ReadDateOnly(item, "valid_from", "items.1.valid_from");
        _ = reader.ReadDate(item, "valid_from", "items.1.valid_date");
        _ = reader.ReadBoolean(item, "paid", "items.1.paid");

        Assert.Equal(
            ["items.1.days", "items.1.paid", "items.1.price", "items.1.product_id", "items.1.type", "items.1.valid_date", "items.1.valid_from"],
            reader.TypeErrors.Keys.Order(StringComparer.Ordinal));
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);
}
