// <copyright file="LocaleCodeTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.UnitTests.Domain.ValueObjects;

public sealed class LocaleCodeTests
{
    [Theory]
    [InlineData("it", "it-CH")]
    [InlineData("de-DE", "de-CH")]
    [InlineData("fr-FR", "fr-CH")]
    [InlineData("it-IT", "it-IT")]
    [InlineData(" IT-it ", "it-IT")]
    [InlineData("en-US", "en")]
    [InlineData("en", "en")]
    public void ResolveBestMatch_MapsToSupportedLocale(string requested, string expected)
    {
        var locale = LocaleCode.ResolveBestMatch(requested);

        Assert.NotNull(locale);
        Assert.Equal(expected, locale.Value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("x")]
    [InlineData("es-ES")]
    public void ResolveBestMatch_UnknownOrEmpty_ReturnsNull(string? requested) =>
        Assert.Null(LocaleCode.ResolveBestMatch(requested));

    [Theory]
    [InlineData("it-CH")]
    [InlineData("DE-ch")]
    [InlineData("  fr-CH  ")]
    public void TryParse_SupportedLocale_ReturnsTrue(string value)
    {
        var ok = LocaleCode.TryParse(value, out var locale);

        Assert.True(ok);
        Assert.NotNull(locale);
        Assert.Contains(locale, LocaleCode.Supported);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("it")]
    [InlineData("es-ES")]
    public void TryParse_UnsupportedLocale_ReturnsFalse(string? value)
    {
        var ok = LocaleCode.TryParse(value, out var locale);

        Assert.False(ok);
        Assert.Null(locale);
    }

    [Fact]
    public void Parse_SupportedLocale_ReturnsSingletonInstance() =>
        Assert.Same(LocaleCode.GermanSwitzerland, LocaleCode.Parse("de-ch"));

    [Fact]
    public void Parse_UnsupportedLocale_ThrowsWithLocaleParameter()
    {
        var exception = Assert.Throws<BusinessRuleViolationException>(() => LocaleCode.Parse("xx-YY"));

        Assert.Equal("unsupported_locale", exception.Code);
        Assert.Equal("xx-YY", exception.Parameters["locale"]);
        Assert.Contains("xx-YY", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Language_ReturnsTwoLetterPrefixOrWholeValue()
    {
        Assert.Equal("it", LocaleCode.ItalianSwitzerland.Language);
        Assert.Equal("it", LocaleCode.ItalianItaly.Language);
        Assert.Equal("fr", LocaleCode.FrenchSwitzerland.Language);
        Assert.Equal("en", LocaleCode.English.Language);
    }

    [Fact]
    public void Default_IsItalianSwitzerland()
    {
        Assert.Same(LocaleCode.ItalianSwitzerland, LocaleCode.Default);
        Assert.Equal("it-CH", LocaleCode.Default.ToString());
    }

    [Fact]
    public void Supported_ListsTheFiveLocalesInOrder() =>
        Assert.Equal(["it-CH", "de-CH", "fr-CH", "en", "it-IT"], LocaleCode.Supported.Select(l => l.Value));
}
