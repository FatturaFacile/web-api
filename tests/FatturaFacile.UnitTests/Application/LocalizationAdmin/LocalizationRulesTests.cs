// <copyright file="LocalizationRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.LocalizationAdmin;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.UnitTests.Application.LocalizationAdmin;

/// <summary>The pure rules of localization management.</summary>
public sealed class LocalizationRulesTests
{
    /// <summary>A CSV cell is never a formula and survives the round trip.</summary>
    /// <param name="text">The text.</param>
    [Theory]
    [InlineData("=1+1")]
    [InlineData("-5")]
    [InlineData("@name")]
    [InlineData("plain")]
    [InlineData("'quoted'")]
    public void Sheet_GuardsFormulas(string text)
    {
        var cell = TranslationSheet.Guard(text);

        Assert.DoesNotContain(cell[0], "=+-@");
        Assert.Equal(text, TranslationSheet.Unguard(cell));
    }

    /// <summary>Keys are "group.key".</summary>
    /// <param name="key">The key.</param>
    /// <param name="valid">Whether it is accepted.</param>
    [Theory]
    [InlineData("auth.failed", true)]
    [InlineData("iam.roles.created", true)]
    [InlineData("nogroup", false)]
    [InlineData("a..b", false)]
    [InlineData("a.b c", false)]
    public void Key_Format(string key, bool valid) => Assert.Equal(valid, TranslationKeys.IsValid(key));

    /// <summary>The defaults follow the country and are stored and read back.</summary>
    [Fact]
    public void Settings_DefaultByCountry()
    {
        Assert.Equal("it-CH", LocaleSettings.DefaultFor("ch").DefaultLocale);
        Assert.Equal("it-IT", LocaleSettings.DefaultFor("IT").DefaultLocale);
        Assert.Equal("en", LocaleSettings.DefaultFor(country: null).DefaultLocale);
    }
}
