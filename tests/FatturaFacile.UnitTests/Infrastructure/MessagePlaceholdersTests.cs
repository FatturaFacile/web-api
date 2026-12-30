// <copyright file="MessagePlaceholdersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.UnitTests.Infrastructure;

public sealed class MessagePlaceholdersTests
{
    [Theory]
    [InlineData("Hello {name}, you have {count} items", "count,name")]
    [InlineData("No placeholders here", "")]
    [InlineData("Order :code of :customer", ":code,:customer")]
    [InlineData("{count, plural, =0 {None} one {# day} other {# days}}", "count")]
    [InlineData("{n, plural, one {{who} has one} other {{who} has #}}", "n,who")]
    [InlineData("{gender, select, male {He} female {She} other {They}}", "gender")]
    [InlineData("Use {{variable}} to insert a value", "")]
    [InlineData("{count, number}", "count")]
    [InlineData("{ not an argument } and {open", "")]
    [InlineData("Ratio 12:30 and https://x and a:b and Note: text", "")]
    [InlineData("{0} then {1}", "0,1")]
    // An unclosed brace is literal text, as in "{open": only the complete block inside it is an argument
    [InlineData("{who, select, a {x} b {unterminated", "x")]
    public void Extract_FindsTheArguments(string text, string expected) =>
        Assert.Equal(expected.Length == 0 ? [] : expected.Split(','), MessagePlaceholders.Extract(text));
}
