// <copyright file="ReportWriterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.IO.Compression;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.LiquidityPlanning.Alerts;
using FatturaFacile.Application.LiquidityPlanning.Common;
using FatturaFacile.Application.LiquidityPlanning.Forecast;
using FatturaFacile.Application.LiquidityPlanning.Overview;
using FatturaFacile.Domain.LiquidityPlanning;

namespace FatturaFacile.UnitTests.LiquidityPlanning;

/// <summary>The texts, the PDF and the workbook of the liquidity report.</summary>
public sealed class ReportWriterTests
{
    private static readonly DateOnly Start = new(2027, 1, 1);

    private static readonly LiquidityTexts Texts = new(new Dictionary<string, string>
    {
        ["lpApi.report.title"] = "Liquidity report – board",
        ["lpApi.export.as_of"] = "As of",
        ["lpApi.export.sheet.summary"] = "Summary",
        ["lpApi.export.sheet.daily"] = "Daily",
        ["lpApi.export.sheet.weekly"] = "Weekly",
        ["lpApi.export.sheet.dscr"] = "DSCR detail",
        ["lpApi.export.sheet.alerts"] = "Alerts",
        ["lpApi.eba.leverage"] = "Leverage",
        ["lpApi.eba.leverage.not_applicable"] = "PFN :pfn :currency is not computable",
        ["lpApi.status.ok"] = "In order",
        ["lpApi.severity.critical"] = "Critical",
        ["lpApi.alert_status.open"] = "Open",
        ["lpApi.alert.x.title"] = "Low cash",
        ["lpApi.alert.x.message"] = "Cash drops to :amount :currency’s floor",
    });

    [Fact]
    public void Texts_ReplaceThePlaceholders_LongestNameFirst_AndFallBackToTheKey()
    {
        var texts = new LiquidityTexts(new Dictionary<string, string> { ["k"] = "From :date to :min_date, :min" });

        Assert.Equal("From a to b, c", texts.Get("k", new Dictionary<string, string> { ["date"] = "a", ["min_date"] = "b", ["min"] = "c" }));
        Assert.Equal("From :date to :min_date, :min", texts.Get("k"));
        Assert.Equal("missing.key", texts.Get("missing.key", new Dictionary<string, string> { ["a"] = "b" }));
    }

    [Fact]
    public void Texts_ResolveTheLocale_OfTheRequestOrTheCulture()
    {
        Assert.Equal("de-CH", LiquidityTextsLoader.Resolve("de").Value);
        Assert.Equal("fr-CH", LiquidityTextsLoader.Resolve("fr").Value);
        Assert.Equal("en", LiquidityTextsLoader.Resolve("en").Value);
        Assert.Equal("it-CH", LiquidityTextsLoader.Resolve("it").Value);
        Assert.NotNull(LiquidityTextsLoader.Resolve(requested: null));
        Assert.NotNull(LiquidityTextsLoader.Resolve("xx"));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Pdf_IsAValidDocument_WithTheSectionsOfTheReport(bool scenario)
    {
        var pdf = ReportPdfWriter.Write(Report(scenario), Texts);

        var text = Encoding.Latin1.GetString(pdf);
        Assert.StartsWith("%PDF-1.4", text, StringComparison.Ordinal);
        Assert.Contains("Liquidity report - board", text, StringComparison.Ordinal);
        Assert.Contains("Acme SA", text, StringComparison.Ordinal);
        Assert.Contains("PFN 0.00 CHF is not computable", text, StringComparison.Ordinal);
        Assert.Contains("Critical: Low cash.", text, StringComparison.Ordinal);
        Assert.Contains("floor", text, StringComparison.Ordinal);
    }

    [Fact]
    public void Pdf_SaysThereAreNoAlerts_WhenNoneIsActive()
    {
        var report = Report(scenario: false);
        var quiet = report with { Overview = report.Overview with { Alerts = [] } };

        var text = Encoding.Latin1.GetString(ReportPdfWriter.Write(quiet, Texts));

        Assert.Contains("lpApi.report.no_alerts", text, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(false, 8)]
    [InlineData(true, 9)]
    public void Workbook_HasTheFiveSheets_AndTheScenarioColumn(bool scenario, int seriesColumns)
    {
        var bytes = ForecastWorkbookWriter.Write(Report(scenario), Texts);

        using var archive = new ZipArchive(new MemoryStream(bytes), ZipArchiveMode.Read);
        var workbook = Read(archive, "xl/workbook.xml");
        foreach (var name in new[] { "Summary", "Daily", "Weekly", "DSCR detail", "Alerts" })
        {
            Assert.Contains($"name=\"{name}\"", workbook, StringComparison.Ordinal);
        }

        var daily = Read(archive, "xl/worksheets/sheet2.xml");
        Assert.Equal(seriesColumns, daily.Split("<row r=\"2\"", 2)[1].Split("</row>", 2)[0].Split("<c ", StringSplitOptions.None).Length - 1);
        Assert.Contains("Acme SA", Read(archive, "xl/worksheets/sheet1.xml"), StringComparison.Ordinal);
        Assert.Contains("Cash drops to 5.00 CHF", Read(archive, "xl/worksheets/sheet5.xml"), StringComparison.Ordinal);
    }

    private static string Read(ZipArchive archive, string path)
    {
        using var reader = new StreamReader(archive.GetEntry(path)!.Open());
        return reader.ReadToEnd();
    }

    private static ReportDto Report(bool scenario)
    {
        List<ForecastFlow> flows =
        [
            new(Start.AddDays(2), ForecastFlow.Inflow, ForecastFlow.Certain, "receivable", "INV", 100m),
            new(Start.AddDays(5), ForecastFlow.Outflow, ForecastFlow.Probable, "debt_principal", "LOAN", 40m),
        ];
        var settings = new LiquiditySettings();
        var baseline = ProjectionBuilder.Build(1000m, flows, Start);
        var context = new IndicatorContext(1000m, Start, 180, settings, new LedgerPosition(0m, 0m, 0m));
        var indicators = IndicatorService.Compute(flows, baseline, context);
        var changed = ScenarioApplier.Apply(flows, new Levers { CollectionDelayDays = 10 }, Start);
        var other = ProjectionBuilder.Build(1000m, changed, Start);
        var pair = new IndicatorPairDto { Baseline = indicators, Scenario = scenario ? IndicatorService.Compute(changed, other, context) : null };
        var overview = new OverviewDto
        {
            AsOf = "2027-01-01",
            Currency = "CHF",
            Jurisdiction = "IT",
            OpeningCash = "1000.00",
            Baseline = baseline.Dto,
            Scenario = scenario ? other.Dto : null,
            Horizons = [.. baseline.Horizons.Select((h, i) => new HorizonDto { Days = h.Days, Baseline = h, Scenario = scenario ? other.Horizons[i] : null })],
            Indicators = pair,
            Alerts =
            [
                new LiquidityAlertDto
                {
                    Severity = "critical",
                    Status = "open",
                    TitleKey = "lpApi.alert.x.title",
                    MessageKey = "lpApi.alert.x.message",
                    Params = new Dictionary<string, JsonElement>(StringComparer.Ordinal) { ["amount"] = JsonSerializer.SerializeToElement("5.00"), ["currency"] = JsonSerializer.SerializeToElement("CHF") },
                    DetectedAt = new DateTime(2027, 1, 1, 8, 0, 0, DateTimeKind.Utc),
                },
            ],
        };
        return new ReportDto
        {
            GeneratedAt = "2027-01-01T08:00:00+00:00",
            Company = new ReportCompanyDto { Name = "Acme SA", TaxId = "CHE-1" },
            AsOf = "2027-01-01",
            Currency = "CHF",
            Jurisdiction = "IT",
            Overview = overview,
            Eba = new EbaDto
            {
                Sections =
                [
                    new ReportSectionDto { Key = "leverage", TitleKey = "lpApi.eba.leverage", Status = "ok", SummaryKey = "lpApi.eba.leverage.not_applicable", Params = new Dictionary<string, string> { ["pfn"] = "0.00", ["currency"] = "CHF" } },
                ],
            },
        };
    }
}
