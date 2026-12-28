// <copyright file="MigrationParsingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.IO.Compression;
using System.Text;
using FatturaFacile.Application.DataMigration;

namespace FatturaFacile.UnitTests.DataMigration;

/// <summary>Reading untrusted files and their values.</summary>
public sealed class MigrationParsingTests
{
    private const string Invoice =
        "<p:FatturaElettronica xmlns:p=\"urn:test\">" +
        "<FatturaElettronicaHeader>" +
        "<CedentePrestatore><DatiAnagrafici><IdFiscaleIVA><IdPaese>IT</IdPaese><IdCodice>00743110157</IdCodice></IdFiscaleIVA><Anagrafica><Denominazione>Own Srl</Denominazione></Anagrafica></DatiAnagrafici></CedentePrestatore>" +
        "<CessionarioCommittente><DatiAnagrafici><Anagrafica><Nome>Mario</Nome><Cognome>Rossi</Cognome></Anagrafica></DatiAnagrafici><Sede><Indirizzo>Via Roma 1</Indirizzo><CAP>20100</CAP><Comune>Milano</Comune><Nazione>IT</Nazione></Sede></CessionarioCommittente>" +
        "</FatturaElettronicaHeader>" +
        "<FatturaElettronicaBody>" +
        "<DatiGenerali><DatiGeneraliDocumento><Divisa>EUR</Divisa><Data>2025-03-01</Data><Numero>7</Numero></DatiGeneraliDocumento></DatiGenerali>" +
        "<DatiBeniServizi><DettaglioLinee><Descrizione>Consulting</Descrizione><PrezzoUnitario>100.00</PrezzoUnitario><AliquotaIVA>22.00</AliquotaIVA></DettaglioLinee><DatiRiepilogo><ImponibileImporto>100.00</ImponibileImporto><Imposta>22.00</Imposta></DatiRiepilogo></DatiBeniServizi>" +
        "</FatturaElettronicaBody>" +
        "</p:FatturaElettronica>";

    /// <summary>Numbers follow the separators of the file and are never silently zero.</summary>
    /// <param name="text">The input.</param>
    /// <param name="thousands">The configured thousands separator.</param>
    /// <param name="expected">The amount, or null.</param>
    [Theory]
    [InlineData("1'234.50", "'", "1234.50")]
    [InlineData("1.234,50", ".", "1234.50")]
    [InlineData("1,234.50", "", "1234.50")]
    [InlineData("12,5", ".", "12.5")]
    [InlineData("1.000", ".", "1000")]
    [InlineData("1.000", "", "1.000")]
    [InlineData("1.000.000", "", "1000000")]
    [InlineData("abc", "", null)]
    [InlineData("1e5", "", null)]
    [InlineData("9999999999999", "", null)]
    public void ParseAmount_FollowsTheFile(string text, string thousands, string? expected)
    {
        var parsed = MigrationValues.ParseAmount(text, new MigrationTransformations { ThousandSeparator = thousands });

        Assert.Equal(expected is null ? null : decimal.Parse(expected, System.Globalization.CultureInfo.InvariantCulture), parsed);
    }

    /// <summary>Dates use the format of the file and a few unambiguous ones.</summary>
    [Fact]
    public void ParseDate_ReadsKnownFormats()
    {
        var day = new DateOnly(2025, 3, 1);

        Assert.Equal(day, MigrationValues.ParseDate("01.03.2025", "d.m.Y"));
        Assert.Equal(day, MigrationValues.ParseDate("2025-03-01", "d/m/Y"));
        Assert.Null(MigrationValues.ParseDate("31.02.2025", "d.m.Y"));
        Assert.Null(MigrationValues.ParseDate("01.03.1800", "d.m.Y"));
    }

    /// <summary>Electronic invoices become counterparties, products and invoices, in a plain or zipped file.</summary>
    [Fact]
    public void Read_FatturaPa()
    {
        var own = new[] { "00743110157" };

        var single = MigrationFileReader.Read(Encoding.UTF8.GetBytes(Invoice), "xml", [], own);
        var zipped = MigrationFileReader.Read(Zip(("a.xml", Invoice), ("b.xml", "<other/>"), ("../evil.xml", "<x/>")), "zip", [], own);
        var purchase = MigrationFileReader.Read(Encoding.UTF8.GetBytes(Invoice), "xml", [MigrationEntities.Vendors], []);

        Assert.Equal(["Customers", "HistoricalInvoices", "Products"], single.Rows.Select(r => r.EntityType).Order(StringComparer.Ordinal));
        Assert.Equal("Mario Rossi", single.Rows.Single(r => string.Equals(r.EntityType, MigrationEntities.Customers, StringComparison.Ordinal)).Values["company_name"]);
        Assert.Equal("122.00", single.Rows.Single(r => string.Equals(r.EntityType, MigrationEntities.HistoricalInvoices, StringComparison.Ordinal)).Values["total_gross"]);
        Assert.Equal(["b.xml"], zipped.SkippedDocuments);
        Assert.Equal("Own Srl", Assert.Single(purchase.Rows).Values["company_name"]);
    }

    /// <summary>Hostile and unreadable files are refused with a reason.</summary>
    /// <param name="content">The file text.</param>
    /// <param name="extension">The kind.</param>
    /// <param name="code">The reason.</param>
    [Theory]
    [InlineData("<!DOCTYPE x [<!ENTITY a SYSTEM \"file:///c:/windows/win.ini\">]><x>&a;</x>", "xml", "unreadable_file")]
    [InlineData("<a", "xml", "unreadable_file")]
    [InlineData("name\0x", "csv", "unreadable_file")]
    [InlineData("sku;name\n", "csv", "empty_file")]
    [InlineData("", "csv", "empty_file")]
    [InlineData("not a zip", "zip", "unreadable_file")]
    [InlineData("not a workbook", "xlsx", "unreadable_file")]
    [InlineData("x", "pdf", "unsupported_file")]
    public void Read_RefusesBadFiles(string content, string extension, string code)
    {
        var exception = Assert.Throws<MigrationFileException>(() => MigrationFileReader.Read(Encoding.UTF8.GetBytes(content), extension, [], []));

        Assert.Equal(code, exception.Message);
    }

    /// <summary>Size limits hold for rows, columns, cells, nesting and expanded archives.</summary>
    [Fact]
    public void Read_EnforcesLimits()
    {
        var rows = "name\n" + string.Concat(Enumerable.Repeat("x\n", MigrationFileReader.MaxRows + 1));
        var columns = string.Join(';', Enumerable.Range(0, MigrationFileReader.MaxColumns + 1).Select(i => "c" + i.ToString(System.Globalization.CultureInfo.InvariantCulture))) + "\n1\n";
        var cell = "name\n" + new string('x', MigrationFileReader.MaxCellLength + 1);
        var deep = string.Concat(Enumerable.Repeat("<a>", 40)) + string.Concat(Enumerable.Repeat("</a>", 40));
        var bomb = Zip(("data.csv", new string('a', MigrationFileReader.MaxEntryBytes + 1)));

        Assert.Equal("too_many_rows", Refusal(Encoding.UTF8.GetBytes(rows), "csv"));
        Assert.Equal("too_many_columns", Refusal(Encoding.UTF8.GetBytes(columns), "csv"));
        Assert.Equal("cell_too_long", Refusal(Encoding.UTF8.GetBytes(cell), "csv"));
        Assert.Equal("unreadable_file", Refusal(Encoding.UTF8.GetBytes(deep), "xml"));
        Assert.Equal("archive_too_large", Refusal(bomb, "zip"));
    }

    /// <summary>A zipped table is read into the first requested entity.</summary>
    [Fact]
    public void Read_ZippedTable()
    {
        var parsed = MigrationFileReader.Read(Zip(("data.csv", "sku;name\nA;B\n")), "zip", [MigrationEntities.Products], []);

        Assert.Equal(MigrationEntities.Products, Assert.Single(parsed.Rows).EntityType);
    }

    private static string Refusal(byte[] content, string extension) =>
        Assert.Throws<MigrationFileException>(() => MigrationFileReader.Read(content, extension, [], [])).Message;

    private static byte[] Zip(params (string Name, string Content)[] entries)
    {
        using var stream = new MemoryStream();
        using (var archive = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true))
        {
            foreach (var (name, content) in entries)
            {
                using var writer = new StreamWriter(archive.CreateEntry(name).Open());
                writer.Write(content);
            }
        }

        return stream.ToArray();
    }
}
