// <copyright file="ReceivablesFilterParserTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Receivables.Items;

namespace FatturaFacile.UnitTests.Application.Sales.Receivables.Items;

public sealed class ReceivablesFilterParserTests
{
    [Theory]
    [InlineData("2026-03-01", 2026, 3, 1)]
    [InlineData(" 2026-12-31 ", 2026, 12, 31)]
    public void Day_ParsesIsoDates(string text, int year, int month, int day) =>
        Assert.Equal(new DateOnly(year, month, day), ReceivablesFilterParser.Day(text));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("not a date")]
    public void Day_ReturnsNullForBlankOrInvalidText(string? text) => Assert.Null(ReceivablesFilterParser.Day(text));

    [Theory]
    [InlineData("1", true)]
    [InlineData("TRUE", true)]
    [InlineData("0", false)]
    [InlineData(" false ", false)]
    public void Flag_ParsesBooleans(string text, bool expected) => Assert.Equal(expected, ReceivablesFilterParser.Flag(text));

    [Theory]
    [InlineData(null)]
    [InlineData("maybe")]
    public void Flag_ReturnsNullForUnknownText(string? text) => Assert.Null(ReceivablesFilterParser.Flag(text));

    [Fact]
    public void Text_TrimsAndTurnsBlanksIntoNull()
    {
        Assert.Equal("EUR", ReceivablesFilterParser.Text(" EUR "));
        Assert.Null(ReceivablesFilterParser.Text("  "));
        Assert.Null(ReceivablesFilterParser.Text(null));
    }
}
