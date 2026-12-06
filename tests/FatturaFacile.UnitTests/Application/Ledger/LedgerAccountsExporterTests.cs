// <copyright file="LedgerAccountsExporterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.IO.Compression;
using System.Text;
using System.Xml.Linq;
using FatturaFacile.Application.Ledger;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class LedgerAccountsExporterTests
{
    private readonly LedgerHarness _harness = new();

    [Theory]
    [InlineData("=SUM(A1)", "'=SUM(A1)")]
    [InlineData("+cmd", "'+cmd")]
    [InlineData("-cmd", "'-cmd")]
    [InlineData("@cmd", "'@cmd")]
    [InlineData("-12.5", "-12.5")]
    [InlineData("+3", "+3")]
    [InlineData("plain", "plain")]
    [InlineData("", "")]
    [InlineData(null, "")]
    public void Neutralize_PrefixesFormulasButNotNumbers(string? value, string expected) =>
        Assert.Equal(expected, LedgerAccountsExporter.Neutralize(value));

    [Fact]
    public void ToCsv_WritesABomTheHeaderAndTheRows()
    {
        var bytes = LedgerAccountsExporter.ToCsv(Data());

        Assert.Equal([0xEF, 0xBB, 0xBF], bytes[..3]);
        var lines = Encoding.UTF8.GetString(bytes, 3, bytes.Length - 3).Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(3, lines.Length);
        Assert.StartsWith("\"account_code\";\"account_name\"", lines[0], StringComparison.Ordinal);
        Assert.Contains("\"1000\";\"Account 1000\"", lines[1], StringComparison.Ordinal);
        Assert.Contains("it_general_ledger:22.02 (100.0000%)", lines[1], StringComparison.Ordinal);
        Assert.Contains("\"1010\";\"Account 1010\"", lines[2], StringComparison.Ordinal);
    }

    [Fact]
    public void ToCsv_NeutralizesAndQuotesCells()
    {
        var account = _harness.AddAccount("=1+1");
        account.Describe("say \"hi\"");

        var bytes = LedgerAccountsExporter.ToCsv(Data(account));

        var text = Encoding.UTF8.GetString(bytes);
        Assert.Contains("\"'=1+1\"", text, StringComparison.Ordinal);
        Assert.Contains("\"say \"\"hi\"\"\"", text, StringComparison.Ordinal);
    }

    [Fact]
    public void ToCsv_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => LedgerAccountsExporter.ToCsv(null!));

    [Fact]
    public void ToXlsx_WritesBothSheets()
    {
        var bytes = LedgerAccountsExporter.ToXlsx(Data());

        using var archive = new ZipArchive(new MemoryStream(bytes));
        var workbook = Read(archive, "xl/workbook.xml");
        Assert.Contains("Chart of Accounts", workbook, StringComparison.Ordinal);
        Assert.Contains("Account Mappings", workbook, StringComparison.Ordinal);
        var accounts = Read(archive, "xl/worksheets/sheet1.xml");
        Assert.Contains("<v>1</v>", accounts, StringComparison.Ordinal);
        var mappings = Read(archive, "xl/worksheets/sheet2.xml");
        Assert.Contains("<v>100</v>", mappings, StringComparison.Ordinal);
    }

    [Fact]
    public void ToXlsx_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => LedgerAccountsExporter.ToXlsx(null!));

    [Fact]
    public void ToXml_WritesTheMetadataTheAccountsAndTheMappings()
    {
        var tenant = Guid.NewGuid();
        var generatedAt = new DateTimeOffset(2026, 3, 4, 5, 6, 7, TimeSpan.Zero);

        var bytes = LedgerAccountsExporter.ToXml(Data(), tenant, "ch_kmu_pme", generatedAt);

        var root = XDocument.Parse(Encoding.UTF8.GetString(bytes)).Root!;
        Assert.Equal("ChartOfAccountsAuditExport", root.Name.LocalName);
        Assert.Equal("2026-03-04T05:06:07+00:00", (string?)root.Attribute("generatedAt"));
        Assert.Equal(tenant.ToString(), root.Element("Metadata")!.Element("TenantId")!.Value);
        Assert.Equal("ch_kmu_pme", root.Element("Metadata")!.Element("TemplateFilter")!.Value);
        Assert.Equal("2", root.Element("Metadata")!.Element("TotalAccounts")!.Value);
        Assert.Equal(2, root.Element("Accounts")!.Elements("Account").Count());
        var mapping = Assert.Single(root.Element("Mappings")!.Elements("Mapping"));
        Assert.Equal("1000", mapping.Element("SourceCode")!.Value);
        Assert.Equal("100.0000", mapping.Element("AllocationPercentage")!.Value);
    }

    [Fact]
    public void ToXml_DefaultsTheFilterAndTheTenant()
    {
        var bytes = LedgerAccountsExporter.ToXml(Data(), tenantId: null, templateCode: null, DateTimeOffset.UnixEpoch);

        var root = XDocument.Parse(Encoding.UTF8.GetString(bytes)).Root!;
        Assert.Equal("all", root.Element("Metadata")!.Element("TemplateFilter")!.Value);
        Assert.Equal(string.Empty, root.Element("Metadata")!.Element("TenantId")!.Value);
    }

    [Fact]
    public void ToXml_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => LedgerAccountsExporter.ToXml(null!, null, null, DateTimeOffset.UnixEpoch));

    [Fact]
    public void Columns_AreStable()
    {
        Assert.Equal(18, LedgerAccountsExporter.AccountColumns.Count);
        Assert.Equal(11, LedgerAccountsExporter.MappingColumns.Count);
    }

    private static string Read(ZipArchive archive, string path)
    {
        using var reader = new StreamReader(archive.GetEntry(path)!.Open(), Encoding.UTF8);
        return reader.ReadToEnd();
    }

    private LedgerExportData Data(params LedgerAccount[] extra)
    {
        var root = _harness.AddAccount("1000");
        var child = _harness.AddAccount("1010", root);
        _ = _harness.AddMapping(root, "22.02");
        var accounts = new List<LedgerAccount> { root, child };
        accounts.AddRange(extra.Where(a => !accounts.Contains(a)));
        var mappings = _harness.Mappings.Items.ToList();
        return new LedgerExportData(
            accounts,
            mappings,
            accounts.ToDictionary(a => a.Id),
            mappings,
            LedgerReferenceCodes.Empty);
    }
}
