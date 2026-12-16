// <copyright file="ForecastWorkbookWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.LiquidityPlanning.Common;
using FatturaFacile.Application.LiquidityPlanning.Forecast;

namespace FatturaFacile.Application.LiquidityPlanning.Overview;

/// <summary>
/// Renders the board and bank report as an .xlsx workbook for investors and management committees (Laravel "ReportExporter::xlsx"),
/// with the labels of the requested locale: the summary, the daily and the weekly series, the DSCR detail and the alerts.
/// </summary>
public static class ForecastWorkbookWriter
{
    /// <summary>Writes the workbook.</summary>
    /// <param name="report">The report.</param>
    /// <param name="texts">The texts of the locale.</param>
    /// <returns>The bytes of the workbook.</returns>
    public static byte[] Write(ReportDto report, LiquidityTexts texts)
    {
        ArgumentNullException.ThrowIfNull(report);
        ArgumentNullException.ThrowIfNull(texts);
        var overview = report.Overview;
        var scenario = overview.Scenario;
        var workbook = new XlsxWorkbookWriter();
        List<IReadOnlyList<object?>> summary =
        [
            Row(texts.Get("lpApi.export.opening_cash"), Number(overview.OpeningCash)),
            Row(),
            Row([texts.Get("lpApi.export.horizon"), texts.Get("lpApi.export.inflows"), texts.Get("lpApi.export.outflows"), texts.Get("lpApi.export.net"), texts.Get("lpApi.export.closing"), texts.Get("lpApi.export.min_balance"), .. scenario is null ? Array.Empty<object?>() : [texts.Get("lpApi.export.scenario_closing"), texts.Get("lpApi.export.scenario_min_balance")]]),
        ];
        foreach (var horizon in overview.Horizons)
        {
            var b = horizon.Baseline;
            summary.Add(Row([horizon.Days, Number(b.Inflows), Number(b.Outflows), Number(b.Net), Number(b.ClosingBalance), Number(b.MinBalance), .. scenario is null || horizon.Scenario is null ? Array.Empty<object?>() : [Number(horizon.Scenario.ClosingBalance), Number(horizon.Scenario.MinBalance)]]));
        }

        summary.Add(Row());
        summary.Add(Row([texts.Get("lpApi.export.indicator"), texts.Get("lpApi.export.baseline"), .. scenario is null ? Array.Empty<object?>() : [texts.Get("lpApi.export.scenario")]]));
        summary.AddRange(ReportIndicatorRows.Build(overview.Indicators, texts).Select(row => Row([.. row])));
        summary.Add(Row());
        foreach (var section in report.Eba.Sections)
        {
            summary.Add(Row(texts.Get(section.TitleKey), texts.Get("lpApi.status." + section.Status), texts.Get(section.SummaryKey, section.Params)));
        }

        _ = workbook.AddSheet(
            texts.Get("lpApi.export.sheet.summary"),
            [texts.Get("lpApi.export.title"), report.Company.Name, texts.Get("lpApi.export.as_of"), report.AsOf, texts.Get("lpApi.export.currency"), report.Currency],
            summary);
        var seriesHeader = new List<string> { texts.Get("lpApi.export.date"), texts.Get("lpApi.export.inflows"), texts.Get("lpApi.export.outflows"), texts.Get("lpApi.export.net"), texts.Get("lpApi.export.closing"), texts.Get("lpApi.tier.certain"), texts.Get("lpApi.tier.probable"), texts.Get("lpApi.tier.estimated") };
        if (scenario is not null)
        {
            seriesHeader.Add(texts.Get("lpApi.export.scenario_closing"));
        }

        _ = workbook.AddSheet(
            texts.Get("lpApi.export.sheet.daily"),
            seriesHeader,
            [.. overview.Baseline.Daily.Select((point, index) => Row([point.Date, Number(point.Inflows), Number(point.Outflows), Number(point.Net), Number(point.Closing), .. TierNets(point.Tiers), .. scenario is null ? Array.Empty<object?>() : [Number(scenario.Daily[index].Closing)]]))]);
        _ = workbook.AddSheet(
            texts.Get("lpApi.export.sheet.weekly"),
            seriesHeader,
            [.. overview.Baseline.Weekly.Select((point, index) => Row([point.Date, Number(point.Inflows), Number(point.Outflows), Number(point.Net), Number(point.Closing), .. TierNets(point.Tiers), .. scenario is null ? Array.Empty<object?>() : [Number(scenario.Weekly[index].Closing)]]))]);
        _ = workbook.AddSheet(
            texts.Get("lpApi.export.sheet.dscr"),
            [texts.Get("lpApi.export.date"), texts.Get("lpApi.export.kind"), texts.Get("lpApi.export.category"), texts.Get("lpApi.export.tier"), texts.Get("lpApi.export.description"), texts.Get("lpApi.export.amount")],
            [.. overview.Indicators.Baseline.Dscr.Lines.Select(line => Row(line.Date, texts.Get("lpApi.dscr_kind." + line.Kind), texts.Get("lpApi.category." + line.Category), texts.Get("lpApi.tier." + line.Tier), line.Label ?? string.Empty, Number(line.Amount)))]);
        _ = workbook.AddSheet(
            texts.Get("lpApi.export.sheet.alerts"),
            [texts.Get("lpApi.export.severity"), texts.Get("lpApi.export.status"), texts.Get("lpApi.export.title"), texts.Get("lpApi.export.description"), texts.Get("lpApi.export.date")],
            [.. overview.Alerts.Select(alert => Row(texts.Get("lpApi.severity." + alert.Severity), texts.Get("lpApi.alert_status." + alert.Status), texts.Get(alert.TitleKey), texts.Get(alert.MessageKey, AlertValues(alert)), alert.DetectedAt.ToString("O", CultureInfo.InvariantCulture)))]);
        return workbook.ToArray();
    }

    /// <summary>Gets the values that fill the message of an alert.</summary>
    /// <param name="alert">The alert.</param>
    /// <returns>The values by name.</returns>
    public static IReadOnlyDictionary<string, string> AlertValues(Alerts.LiquidityAlertDto alert)
    {
        ArgumentNullException.ThrowIfNull(alert);
        return alert.Params.ToDictionary(pair => pair.Key, pair => pair.Value.ToString(), StringComparer.Ordinal);
    }

    private static IReadOnlyList<object?> Row(params object?[] cells) => cells;

    private static decimal Number(string value) => decimal.Parse(value, CultureInfo.InvariantCulture);

    private static IEnumerable<object?> TierNets(IReadOnlyDictionary<string, TierAmountsDto> tiers) =>
        ForecastFlow.Tiers.Select(tier => (object?)(Number(tiers[tier].Inflows) - Number(tiers[tier].Outflows)));
}
