// <copyright file="ToolPdfTextTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Tools;

namespace FatturaFacile.UnitTests.Application;

/// <summary>Text of the printed calculations.</summary>
public sealed class ToolPdfTextTests
{
    /// <summary>Characters outside Latin-1 become plain ones.</summary>
    [Fact]
    public void Clean_ReplacesTypography()
    {
        Assert.Equal("l'a \"b\" - c... d e", ToolPdfText.Clean("l\u2019a \u201Cb\u201D \u2013 c\u2026 d\ne"));
        Assert.Equal(string.Empty, ToolPdfText.Clean(null));
    }

    /// <summary>Long texts break between words within the line width.</summary>
    [Fact]
    public void Wrap_BreaksBetweenWords()
    {
        var lines = ToolPdfText.Wrap(string.Join(' ', Enumerable.Repeat("abcdefghi", 20)));

        Assert.All(lines, line => Assert.True(line.Length <= ToolPdfText.LineWidth));
        Assert.All(lines, line => Assert.All(line.Split(' '), word => Assert.Equal("abcdefghi", word)));
        Assert.Equal(3, lines.Count);
        Assert.Empty(ToolPdfText.Wrap(string.Empty));
    }

    /// <summary>Amounts, numbers and durations.</summary>
    [Fact]
    public void Formats()
    {
        Assert.Equal("1'234.50", ToolPdfText.Money(1234.5m));
        Assert.Equal("7.5", ToolPdfText.Number(7.50m));
        Assert.Equal("8:05", ToolPdfText.Duration(485));
        Assert.Equal("-0:30", ToolPdfText.Duration(-30));
    }
}
