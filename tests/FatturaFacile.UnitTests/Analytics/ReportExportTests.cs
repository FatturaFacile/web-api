// <copyright file="ReportExportTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using System.Text.Json;
using FatturaFacile.Application.Analytics.Export;
using FatturaFacile.Application.Analytics.Pivot;
using FatturaFacile.Application.Analytics.Semantic;

namespace FatturaFacile.UnitTests.Analytics;

public sealed class ReportExportTests
{
    private static readonly ExportWords Words = new("Total", "Subtotal", "Grand total", "Yes", "No");

    private static readonly ExportTable Table = new(
        [new("name", "Name", "dimension", "string"), new("date", "Date", "dimension", "date"), new("amount", "Amount", "measure", Unit: MeasureUnits.Currency, Additive: true)],
        [
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["name"] = "=HYPERLINK(1)", ["date"] = "2026-03-04", ["amount"] = "-1234.50" },
        ],
        Truncated: false);

    [Fact]
    public void Csv_NeutralisesFormulas()
    {
        var text = Encoding.UTF8.GetString(ReportFileWriter.Csv(Table, regional: null, excel: false, Words));

        Assert.Equal("\"name\",\"date\",\"amount\"\r\n\"'=HYPERLINK(1)\",\"2026-03-04\",\"-1234.50\"\r\n", text);
    }

    [Theory]
    [InlineData("it-IT", ";", "04/03/2026", "-1.234,50")]
    [InlineData("en", ",", "2026-03-04", "-1,234.50")]
    [InlineData("de-CH", ";", "04.03.2026", "-1'234.50")]
    public void Csv_FollowsTheRegion(string locale, string delimiter, string date, string amount)
    {
        var text = Encoding.UTF8.GetString(ReportFileWriter.Csv(Table, new RegionalFormat(locale), excel: true, Words));

        Assert.Contains($"\"'=HYPERLINK(1)\"{delimiter}\"{date}\"{delimiter}\"{amount}\"", text, StringComparison.Ordinal);
    }

    [Fact]
    public void XlsxAndJson_AreWritten()
    {
        var xlsx = ReportFileWriter.Xlsx(Table, localized: true, Words);
        using var json = JsonDocument.Parse(ReportFileWriter.Json(Table, "sales"));

        Assert.Equal((byte)'P', xlsx[0]);
        Assert.Equal("-1234.50", json.RootElement.GetProperty("totals").GetProperty("amount").GetString());
        Assert.Equal(1, json.RootElement.GetProperty("meta").GetProperty("row_count").GetInt32());
    }

    [Fact]
    public void Flatten_AddsColumnsAndCaptions()
    {
        var cell = new PivotCellDto(new Dictionary<string, object?>(StringComparer.Ordinal) { ["amount"] = "1.00" }, new Dictionary<string, PivotStyleDto>(StringComparer.Ordinal));
        var pivot = new PivotResultDto(
            [new("name", "Name", "string", Granularity: null), new("uom", "Unit", "string", Granularity: null)],
            [new("date", "Date", "date", "month")],
            [new("amount", "Amount", MeasureUnits.Currency, "currency", Calculated: false)],
            [new(0, ["2026-03-01"], "2026-03-01")],
            HasTotalColumn: true,
            [
                new(PivotRowDto.Data, 2, ["a", "h"], "a / h", [cell], cell),
                new(PivotRowDto.Subtotal, 1, ["a"], "a", [cell], cell),
                new(PivotRowDto.GrandTotal, 0, [], "-", [null], cell),
            ],
            Chart: null,
            new PivotMetaDto("sales", Truncated: false, new PivotLayout(["name", "uom"], ["date"], Subtotals: true, GrandTotals: true)));

        var table = PivotTableFlattener.Flatten(pivot, Words);

        Assert.Equal(["name", "uom", "c0_amount", "t_amount"], table.Columns.Select(c => c.Key));
        Assert.Equal("Subtotal", table.Rows[1]["uom"]);
        Assert.Equal("Grand total", table.Rows[2]["name"]);
        Assert.Null(table.Rows[2]["c0_amount"]);
    }
}
