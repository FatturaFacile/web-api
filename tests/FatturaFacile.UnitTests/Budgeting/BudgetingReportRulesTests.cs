// <copyright file="BudgetingReportRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.IO.Compression;
using System.Text;
using FatturaFacile.Application.Budgeting.Actuals;
using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Application.Budgeting.Exchange;
using FatturaFacile.Application.Budgeting.Lines;
using FatturaFacile.Application.Budgeting.Variance;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Domain.Budgeting;

namespace FatturaFacile.UnitTests.Budgeting;

/// <summary>The variance, volume and import rules of the budgets.</summary>
public sealed class BudgetingReportRulesTests
{
    private static readonly Guid Account = Guid.NewGuid();

    private static readonly Guid Center = Guid.NewGuid();

    [Theory]
    [InlineData(0, 100, false, "green")]
    [InlineData(50, 100, true, "green")]
    [InlineData(5, 100, false, "green")]
    [InlineData(8, 100, false, "amber")]
    [InlineData(11, 100, false, "red")]
    [InlineData(1, 0, false, "red")]
    public void TrafficLight_FollowsTheThresholds(int variance, int budget, bool favorable, string expected) =>
        Assert.Equal(expected, BudgetVarianceMath.TrafficLight(variance, budget, favorable, 5m, 10m));

    [Fact]
    public void Percent_IsNullWithoutABase()
    {
        Assert.Null(BudgetVarianceMath.Percent(10m, 0m));
        Assert.Equal("33.3", BudgetVarianceMath.Percent(1m, 3m));
    }

    [Fact]
    public void Effects_AddUpToTheVariance()
    {
        var effects = BudgetVarianceMath.Effects(1000m, 1300m, 10m, 12m)!;

        Assert.Equal((200m, 100m, 100m), (effects.Volume, effects.Price, effects.BudgetPrice));
        Assert.Equal(108.3333m, effects.ActualPrice);
        Assert.Null(BudgetVarianceMath.Effects(1000m, 1300m, 10m, 0m)!.ActualPrice);
        Assert.Null(BudgetVarianceMath.Effects(1000m, 1300m, null, 12m));
        Assert.Null(BudgetVarianceMath.Effects(1000m, 1300m, 10m, null));
        Assert.Null(BudgetVarianceMath.Effects(1000m, 1300m, 0m, 12m));
    }

    [Fact]
    public void Scope_Month_AndPeriods()
    {
        var key = new BudgetLineKey(Account, Center, null);
        var version = new BudgetVersion { YearStart = new DateOnly(2026, 4, 1) };

        Assert.True(new BudgetVarianceScope().Matches(key));
        Assert.True(new BudgetVarianceScope(Account, Center).Matches(key));
        Assert.False(new BudgetVarianceScope(ProjectId: Guid.NewGuid()).Matches(key));
        Assert.True(BudgetMonth.IsValid("2026-12"));
        Assert.False(BudgetMonth.IsValid("2026-13"));
        Assert.False(BudgetMonth.IsValid(null));
        Assert.Equal(new DateOnly(2026, 4, 30), BudgetPeriods.PeriodEnd(version, 1));
        Assert.Equal(1, BudgetPeriods.PeriodOfMonth(version, new DateOnly(2026, 4, 15)));
        Assert.Null(BudgetPeriods.PeriodOfMonth(version, new DateOnly(2026, 3, 1)));
        Assert.Equal(0, BudgetPeriods.CurrentPeriod(version, new DateOnly(2026, 1, 1)));
        Assert.Equal(12, BudgetPeriods.CurrentPeriod(version, new DateOnly(2028, 1, 1)));
    }

    [Fact]
    public void Csv_ReadsQuotesDelimitersAndSkipsEmptyRows()
    {
        var rows = BudgetCsvReader.Read("\uFEFFa;b\r\n\"x;\"\"y\"\"\";2\r\n\r\n;3"u8, 10);
        var commas = BudgetCsvReader.Read("a,b,c\n1,2,3"u8, 1);

        Assert.Equal([1, 2, 4], rows.Select(r => r.Number));
        Assert.Equal(["x;\"y\"", "2"], rows[1].Cells);
        Assert.Equal(["a", "b", "c"], Assert.Single(commas).Cells);
    }

    [Fact]
    public void Xlsx_ReadsWhatTheWriterWrote()
    {
        var bytes = new XlsxWorkbookWriter().AddSheet("Budget", ["account_code", "amount"], [["6500", 1234.5m], [string.Empty, 2]]).ToArray();

        var rows = BudgetXlsxReader.Read(bytes, 10);

        Assert.Equal(["6500", "1234.5"], rows[1].Cells);
        Assert.Equal([string.Empty, "2"], rows[2].Cells);
    }

    [Fact]
    public void Xlsx_ReadsSharedStringsAndScientificNumbers()
    {
        var bytes = Workbook(
            ("xl/workbook.xml", "<workbook xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\"><sheets><sheet name=\"a\" r:id=\"r1\"/></sheets></workbook>"),
            ("xl/_rels/workbook.xml.rels", "<Relationships><Relationship Id=\"r1\" Target=\"/xl/worksheets/sheet1.xml\"/></Relationships>"),
            ("xl/sharedStrings.xml", "<sst><si><r><t>6</t></r><r><t>500</t></r></si></sst>"),
            ("xl/worksheets/sheet1.xml", "<worksheet><sheetData><row><c t=\"s\"><v>0</v></c><c r=\"C1\"><v>1.5E2</v></c><c t=\"s\"><v>9</v></c></row></sheetData></worksheet>"));

        var row = Assert.Single(BudgetXlsxReader.Read(bytes, 10));

        Assert.Equal(["6500", string.Empty, "150", string.Empty], row.Cells);
    }

    [Fact]
    public void Xlsx_RefusesWhatIsNotAWorkbook()
    {
        Assert.Throws<InvalidDataException>(() => BudgetXlsxReader.Read("plain text"u8.ToArray(), 10));
        Assert.Throws<InvalidDataException>(() => BudgetXlsxReader.Read(Workbook(("other.xml", "<a/>")), 10));
        Assert.Throws<InvalidDataException>(() => BudgetXlsxReader.Read(Workbook(("xl/workbook.xml", "<a")), 10));
        Assert.Throws<InvalidDataException>(() => BudgetXlsxReader.Read(Workbook(("xl/workbook.xml", "<a/>"), ("xl/_rels/workbook.xml.rels", "<a/>")), 10));
    }

    [Fact]
    public void Parser_ReportsEveryProblemAndYieldsNoCells()
    {
        var (cells, issues) = Parse(
            "account_code,cost_center_code,project_number,period,amount,quantity,unit_price,notes",
            "6500,CC1,,1,10,,,ok",
            "6500,CC1,,1,20,,,",
            "9999,NO,P1,13,-1,x,-2,");

        Assert.Empty(cells);
        Assert.Equal(
            ["duplicate", "account_unknown", "cost_center_unknown", "project_unknown", "period_invalid", "amount_invalid", "number_invalid", "number_invalid"],
            issues.Select(i => i.Key));
    }

    [Fact]
    public void Parser_ReadsValidRowsAndRequiresTheColumns()
    {
        var (cells, issues) = Parse("Account_Code,period,amount,quantity", "6500,2,\"10,5\",3");
        var (_, missing) = Parse("amount", "1");

        Assert.Empty(issues);
        var cell = Assert.Single(cells);
        Assert.Equal((new BudgetLineKey(Account, null, null), 2, 10.5m, 3m), (cell.Key, cell.Slot, cell.Amount, cell.Quantity));
        Assert.Equal(["account_code", "period"], missing.Select(i => i.Field));
    }

    private static (IReadOnlyList<BudgetImportCell> Cells, IReadOnlyList<BudgetImportIssue> Issues) Parse(params string[] lines)
    {
        var rows = BudgetCsvReader.Read(Encoding.UTF8.GetBytes(string.Join('\n', lines)), 100);
        var codes = new BudgetImportCodes(
            new Dictionary<string, Guid>(StringComparer.Ordinal) { ["6500"] = Account },
            new Dictionary<string, Guid>(StringComparer.Ordinal) { ["CC1"] = Center },
            new Dictionary<string, Guid>(StringComparer.Ordinal));
        return BudgetImportParser.Parse(rows[0], [.. rows.Skip(1)], codes, 12);
    }

    private static byte[] Workbook(params (string Path, string Xml)[] parts)
    {
        using var stream = new MemoryStream();
        using (var archive = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true))
        {
            foreach (var (path, xml) in parts)
            {
                using var writer = new StreamWriter(archive.CreateEntry(path).Open());
                writer.Write(xml);
            }
        }

        return stream.ToArray();
    }
}
