// <copyright file="Gs1ParserTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Scanning;

namespace FatturaFacile.UnitTests.Application.Inventory;

public sealed class Gs1ParserTests
{
    [Fact]
    public void Parse_ReadsTheParenthesisForm()
    {
        var result = Gs1Parser.Parse("(01)04006381333931(10)LOT-7(17)261231(21)SN42");

        Assert.Equal("04006381333931", result["gtin"]);
        Assert.Equal("LOT-7", result["lot"]);
        Assert.Equal("261231", result["expiry"]);
        Assert.Equal("SN42", result["serial"]);
        Assert.Equal("2026-12-31", result["expiry_date"]);
    }

    [Fact]
    public void Parse_ReadsTheElementStringFormWithGroupSeparators()
    {
        const char gs = Gs1Parser.GroupSeparator;

        var result = Gs1Parser.Parse($"]C101040063813339311726063010LOT1{gs}21SER9");

        Assert.Equal("04006381333931", result["gtin"]);
        Assert.Equal("LOT1", result["lot"]);
        Assert.Equal("SER9", result["serial"]);
        Assert.Equal("2026-06-30", result["expiry_date"]);
    }

    [Fact]
    public void Parse_TreatsADayOfZeroAsTheLastDayOfTheMonth()
    {
        var result = Gs1Parser.Parse("(17)260200");

        Assert.Equal("2026-02-28", result["expiry_date"]);
    }

    [Theory]
    [InlineData("(17)261340")]
    [InlineData("(17)260230")]
    [InlineData("(17)26AB31")]
    public void Parse_IgnoresAnExpiryThatIsNotADate(string raw)
        => Assert.False(Gs1Parser.Parse(raw).ContainsKey("expiry_date"));

    [Theory]
    [InlineData("")]
    [InlineData("HELLO")]
    [InlineData("0123")]
    [InlineData("01ABCDEFGHIJKLMN")]
    public void Parse_ReturnsNothingForAPlainCode(string raw)
        => Assert.Empty(Gs1Parser.Parse(raw));

    [Fact]
    public void Parse_StopsAtAnUnknownApplicationIdentifier()
    {
        var result = Gs1Parser.Parse("010400638133393199UNKNOWN");

        Assert.Equal("04006381333931", result["gtin"]);
        Assert.Single(result);
    }

    [Fact]
    public void Parse_RequiresItsArgument()
        => Assert.Throws<ArgumentNullException>(() => Gs1Parser.Parse(null!));

    [Fact]
    public void GtinVariants_ListsTheFormatsOfAGtin()
    {
        var variants = Gs1Parser.GtinVariants("04006381333931");

        Assert.Equal("04006381333931", variants[0]);
        Assert.Contains("4006381333931", variants);
        Assert.Equal(variants.Count, variants.Distinct(StringComparer.Ordinal).Count());
    }

    [Fact]
    public void GtinVariants_PadsShortCodes_AndRequiresItsArgument()
    {
        var variants = Gs1Parser.GtinVariants("1234");

        Assert.Contains("0000000001234", variants);
        Assert.Contains("00001234", variants);
        Assert.Throws<ArgumentNullException>(() => Gs1Parser.GtinVariants(null!));
    }
}
