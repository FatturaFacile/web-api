// <copyright file="VariantAttributesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Inventory.Variants;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation;

namespace FatturaFacile.UnitTests.Application.Inventory;

public sealed class VariantAttributesTests
{
    [Fact]
    public void Options_ReadScalarsAndSkipTheFlag()
    {
        var options = VariantAttributes.Options(Map(/*lang=json,strict*/ "{\"size\":\" M \",\"year\":2026,\"flag\":true,\"nothing\":null,\"discontinue_on_zero_stock\":true}"));

        Assert.Equal("M", options["size"]);
        Assert.Equal("2026", options["year"]);
        Assert.Equal(string.Empty, options["flag"]);
        Assert.Equal(string.Empty, options["nothing"]);
        Assert.DoesNotContain(VariantAttributes.DiscontinueFlag, options.Keys);
        Assert.Empty(VariantAttributes.Options(null));
    }

    [Fact]
    public void MatrixValues_TrimScalarsAndBlankTheRest()
    {
        var values = VariantAttributes.MatrixValues(VariantHarness.Json("[\" S \", 5, null, true]"));

        Assert.Equal(["S", "5", string.Empty, string.Empty], values);
    }

    [Fact]
    public void Flag_TopLevelWinsOverTheAttributesEntry()
    {
        var attributes = Map(/*lang=json,strict*/ "{\"discontinue_on_zero_stock\":true}");

        Assert.False(VariantAttributes.Flag(VariantHarness.Opt<bool?>(false), attributes));
        Assert.True(VariantAttributes.Flag(default, attributes));
        Assert.Null(VariantAttributes.Flag(default, Map(/*lang=json,strict*/ "{\"size\":\"M\"}")));
        Assert.Null(VariantAttributes.Flag(default, null));
        Assert.Null(VariantAttributes.Flag(default, Map(/*lang=json,strict*/ "{\"discontinue_on_zero_stock\":\"maybe\"}")));
    }

    [Theory]
    [InlineData("true", true, true)]
    [InlineData("false", false, true)]
    [InlineData("1", true, true)]
    [InlineData("0", false, true)]
    [InlineData("2", null, false)]
    [InlineData("\"yes\"", true, true)]
    [InlineData("\"On\"", true, true)]
    [InlineData("\"\"", false, true)]
    [InlineData("\"no\"", false, true)]
    [InlineData("\"maybe\"", null, false)]
    [InlineData("null", null, true)]
    [InlineData("{}", null, false)]
    [InlineData("[]", null, false)]
    public void TryReadFlag_AcceptsBooleanLikeValues(string json, bool? expected, bool accepted)
    {
        var result = VariantAttributes.TryReadFlag(VariantHarness.Json(json), out var flag);

        Assert.Equal(accepted, result);
        Assert.Equal(expected, flag);
    }

    [Theory]
    [InlineData("\"abc\"", "abc")]
    [InlineData("12.50", "12.50")]
    [InlineData("true", null)]
    [InlineData("null", null)]
    [InlineData("{}", null)]
    [InlineData("[]", null)]
    public void ScalarText_ReadsStringsAndNumbersOnly(string json, string? expected) =>
        Assert.Equal(expected, VariantAttributes.ScalarText(VariantHarness.Json(json)));

    [Fact]
    public void IsValidValue_And_IsValidName_CheckLengths()
    {
        Assert.True(VariantAttributes.IsValidValue(VariantHarness.Json("\"M\"")));
        Assert.True(VariantAttributes.IsValidValue(VariantHarness.Json("5")));
        Assert.False(VariantAttributes.IsValidValue(VariantHarness.Json("\"  \"")));
        Assert.False(VariantAttributes.IsValidValue(VariantHarness.Json("true")));
        Assert.False(VariantAttributes.IsValidValue(VariantHarness.Json("\"" + new string('x', VariantAttributes.ValueMaxLength + 1) + "\"")));
        Assert.True(VariantAttributes.IsValidName("size"));
        Assert.False(VariantAttributes.IsValidName("   "));
        Assert.False(VariantAttributes.IsValidName(new string('n', VariantAttributes.NameMaxLength + 1)));
        Assert.Throws<ArgumentNullException>(() => VariantAttributes.IsValidName(null!));
    }

    [Theory]
    [InlineData(/*lang=json,strict*/ "{\"size\":\"M\"}", true)]
    [InlineData(/*lang=json,strict*/ "{\"size\":\"M\",\"discontinue_on_zero_stock\":true}", true)]
    [InlineData(/*lang=json,strict*/ "{\"discontinue_on_zero_stock\":true}", false)]
    [InlineData(/*lang=json,strict*/ "{\"discontinue_on_zero_stock\":\"maybe\",\"size\":\"M\"}", false)]
    [InlineData(/*lang=json,strict*/ "{\"size\":\"\"}", false)]
    [InlineData(/*lang=json,strict*/ "{\" \":\"M\"}", false)]
    [InlineData(/*lang=json,strict*/ "{\"a\":\"1\",\"b\":\"1\",\"c\":\"1\",\"d\":\"1\",\"e\":\"1\",\"f\":\"1\"}", false)]
    public void Validate_ChecksNamesValuesFlagAndCount(string json, bool valid)
    {
        var context = new ValidationContext<object>(new object());

        var result = VariantAttributes.Validate(Map(json), context);

        Assert.Equal(valid, result);
        Assert.Throws<ArgumentNullException>(() => VariantAttributes.Validate(null!, context));
        Assert.Throws<ArgumentNullException>(() => VariantAttributes.Validate<object>(Map(json), null!));
    }

    private static Dictionary<string, JsonElement> Map(string json) => JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json)!;
}
