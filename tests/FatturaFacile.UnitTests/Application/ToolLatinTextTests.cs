// <copyright file="ToolLatinTextTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Tools;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The characters a printed card or slip can carry.</summary>
public sealed class ToolLatinTextTests
{
    /// <summary>Western European text stays, other Latin letters lose their marks.</summary>
    /// <param name="entered">The text.</param>
    /// <param name="printed">What is printed.</param>
    [Theory]
    [InlineData(null, "")]
    [InlineData("Zürich, Genève, Città", "Zürich, Genève, Città")]
    [InlineData("  Łukasz   Đorđević  ", "Lukasz Dordevic")]
    [InlineData("Škoda Œuvre 5 \u20AC", "Skoda OEuvre 5 EUR")]
    [InlineData("a\nb", "a b")]
    public void Transliterate_KeepsOrRewrites(string? entered, string printed) =>
        Assert.Equal(printed, ToolLatinText.Transliterate(entered));

    /// <summary>Other alphabets and emoji cannot be printed.</summary>
    /// <param name="entered">The text.</param>
    [Theory]
    [InlineData("\u041C\u0438\u0440")]
    [InlineData("\u4E2D")]
    [InlineData("ok \U0001F600")]
    public void Transliterate_RefusesWhatCannotBePrinted(string entered) => Assert.Null(ToolLatinText.Transliterate(entered));

    /// <summary>An address needs one "@" and a domain with a dot.</summary>
    /// <param name="value">The text.</param>
    /// <param name="valid">Whether it is accepted.</param>
    [Theory]
    [InlineData("anna@example.ch", true)]
    [InlineData("anna@example", false)]
    [InlineData("anna example@x.ch", false)]
    [InlineData("a@b@c.ch", false)]
    [InlineData(null, false)]
    public void Emails(string? value, bool valid) => Assert.Equal(valid, ToolEmails.IsValid(value));
}
