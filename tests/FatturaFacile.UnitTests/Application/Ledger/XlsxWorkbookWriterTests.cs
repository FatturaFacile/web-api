// <copyright file="XlsxWorkbookWriterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.IO.Compression;
using System.Text;
using FatturaFacile.Application.Ledger.Export;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class XlsxWorkbookWriterTests
{
    [Fact]
    public void ToArray_WritesAWorkbookWithTheExpectedParts()
    {
        var bytes = new XlsxWorkbookWriter()
            .AddSheet("First", ["a", "b"], [["x", 5]])
            .AddSheet("Second", ["c"], [])
            .ToArray();

        using var archive = new ZipArchive(new MemoryStream(bytes));
        var names = archive.Entries.Select(e => e.FullName).ToList();
        Assert.Contains("[Content_Types].xml", names);
        Assert.Contains("xl/workbook.xml", names);
        Assert.Contains("xl/styles.xml", names);
        Assert.Contains("xl/worksheets/sheet1.xml", names);
        Assert.Contains("xl/worksheets/sheet2.xml", names);
        Assert.Contains("First", Read(archive, "xl/workbook.xml"), StringComparison.Ordinal);
        Assert.Contains("Second", Read(archive, "xl/workbook.xml"), StringComparison.Ordinal);
    }

    [Fact]
    public void ToArray_WritesTextAndNumericCells()
    {
        var bytes = new XlsxWorkbookWriter()
            .AddSheet("S", ["h"], [["text", 5, 2.5m, 1L, 1.5d, null, true]])
            .ToArray();

        using var archive = new ZipArchive(new MemoryStream(bytes));
        var sheet = Read(archive, "xl/worksheets/sheet1.xml");
        Assert.Contains("<v>5</v>", sheet, StringComparison.Ordinal);
        Assert.Contains("<v>2.5</v>", sheet, StringComparison.Ordinal);
        Assert.Contains("<v>1.5</v>", sheet, StringComparison.Ordinal);
        Assert.Contains(">text<", sheet, StringComparison.Ordinal);
        Assert.Contains(">True<", sheet, StringComparison.Ordinal);
        Assert.Contains("r=\"A1\"", sheet, StringComparison.Ordinal);
        Assert.Contains("r=\"G2\"", sheet, StringComparison.Ordinal);
    }

    [Fact]
    public void ToArray_DropsCharactersXmlCannotCarry()
    {
        var bytes = new XlsxWorkbookWriter()
            .AddSheet("S", ["h"], [["a\u0001bc\u0000￾d"]])
            .ToArray();

        using var archive = new ZipArchive(new MemoryStream(bytes));
        Assert.Contains(">abcd<", Read(archive, "xl/worksheets/sheet1.xml"), StringComparison.Ordinal);
    }

    [Fact]
    public void ToArray_NamesColumnsBeyondZ()
    {
        var header = Enumerable.Range(0, 28).Select(i => "h" + i.ToString(CultureInfo.InvariantCulture)).ToList();

        var bytes = new XlsxWorkbookWriter().AddSheet("S", header, []).ToArray();

        using var archive = new ZipArchive(new MemoryStream(bytes));
        var sheet = Read(archive, "xl/worksheets/sheet1.xml");
        Assert.Contains("r=\"Z1\"", sheet, StringComparison.Ordinal);
        Assert.Contains("r=\"AA1\"", sheet, StringComparison.Ordinal);
        Assert.Contains("r=\"AB1\"", sheet, StringComparison.Ordinal);
    }

    [Fact]
    public void ToArray_RejectsAWorkbookWithoutSheets() =>
        Assert.Throws<InvalidOperationException>(() => new XlsxWorkbookWriter().ToArray());

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("this sheet name is longer than 31 characters")]
    public void AddSheet_RejectsABadName(string name) =>
        Assert.Throws<ArgumentException>(() => new XlsxWorkbookWriter().AddSheet(name, [], []));

    [Fact]
    public void AddSheet_RejectsNulls()
    {
        Assert.Throws<ArgumentNullException>(() => new XlsxWorkbookWriter().AddSheet("S", null!, []));
        Assert.Throws<ArgumentNullException>(() => new XlsxWorkbookWriter().AddSheet("S", [], null!));
    }

    private static string Read(ZipArchive archive, string path)
    {
        using var reader = new StreamReader(archive.GetEntry(path)!.Open(), Encoding.UTF8);
        return reader.ReadToEnd();
    }
}
