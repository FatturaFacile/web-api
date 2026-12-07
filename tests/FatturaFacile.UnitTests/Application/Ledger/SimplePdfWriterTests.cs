// <copyright file="SimplePdfWriterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Application.Ledger.Export;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class SimplePdfWriterTests
{
    [Fact]
    public void Write_MakesAOnePagePdfWithTheTitleAndTheLines()
    {
        var text = Text(SimplePdfWriter.Write("Title", ["first", "second"]));

        Assert.StartsWith("%PDF-1.4\n", text, StringComparison.Ordinal);
        Assert.EndsWith("%%EOF\n", text, StringComparison.Ordinal);
        Assert.Contains("/Count 1", text, StringComparison.Ordinal);
        Assert.Contains("(Title) Tj T* () Tj T* (first) Tj T* (second) Tj", text, StringComparison.Ordinal);
    }

    [Fact]
    public void Write_SplitsALongDocumentIntoPages()
    {
        var lines = Enumerable.Range(1, 100).Select(n => "line " + n.ToString(CultureInfo.InvariantCulture)).ToList();

        var text = Text(SimplePdfWriter.Write("Title", lines));

        Assert.Contains("/Count 3", text, StringComparison.Ordinal);
        Assert.Equal(3, text.Split("/Type /Page /Parent", StringSplitOptions.None).Length - 1);
    }

    [Fact]
    public void Write_EscapesTheSpecialCharactersAndReplacesWhatLatinOneCannotHold()
    {
        var text = Text(SimplePdfWriter.Write("T", ["(a)\\b \u20ac \u00e9"]));

        Assert.Contains("(\\(a\\)\\\\b ? \u00e9) Tj", text, StringComparison.Ordinal);
    }

    [Fact]
    public void Write_PointsTheCrossReferenceTableAtTheTable()
    {
        var bytes = SimplePdfWriter.Write("Title", ["a"]);
        var text = Text(bytes);
        var marker = text.LastIndexOf("startxref\n", StringComparison.Ordinal) + "startxref\n".Length;
        var tail = text[marker..];
        var offset = int.Parse(tail[..tail.IndexOf('\n', StringComparison.Ordinal)], CultureInfo.InvariantCulture);

        Assert.StartsWith("xref", text[offset..], StringComparison.Ordinal);
    }

    [Fact]
    public void Write_RefusesMissingArguments()
    {
        Assert.Throws<ArgumentNullException>(() => SimplePdfWriter.Write(null!, []));
        Assert.Throws<ArgumentNullException>(() => SimplePdfWriter.Write("T", null!));
    }

    private static string Text(byte[] bytes) => Encoding.Latin1.GetString(bytes);
}
