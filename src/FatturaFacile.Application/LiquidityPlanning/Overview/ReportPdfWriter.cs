// <copyright file="ReportPdfWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.LiquidityPlanning.Common;
using FatturaFacile.Application.LiquidityPlanning.Forecast;

namespace FatturaFacile.Application.LiquidityPlanning.Overview;

/// <summary>
/// Renders the board and bank report as a PDF with the labels of the requested locale (Laravel "ReportExporter::pdf"): the rolling
/// projections, the crisis indicators, the EBA aligned sections and the active alerts. The document is plain text in Helvetica (see
/// <see cref="SimplePdfWriter"/>), so characters outside Latin-1 are replaced by the nearest one.
/// </summary>
public static class ReportPdfWriter
{
    private const int LineWidth = 88;

    /// <summary>Writes the PDF.</summary>
    /// <param name="report">The report.</param>
    /// <param name="texts">The texts of the locale.</param>
    /// <returns>The bytes of the PDF file.</returns>
    public static byte[] Write(ReportDto report, LiquidityTexts texts)
    {
        ArgumentNullException.ThrowIfNull(report);
        ArgumentNullException.ThrowIfNull(texts);
        var overview = report.Overview;
        var scenario = overview.Scenario is not null;
        List<string> lines =
        [
            report.Company.Name,
            texts.Get("lpApi.export.as_of") + ": " + report.AsOf + " | " + texts.Get("lpApi.export.currency") + ": " + report.Currency + " | " + texts.Get("lpApi.export.opening_cash") + ": " + Money(overview.OpeningCash),
            string.Empty,
            texts.Get("lpApi.report.horizons"),
        ];
        foreach (var horizon in overview.Horizons)
        {
            var b = horizon.Baseline;
            var line = horizon.Days.ToString(CultureInfo.InvariantCulture).PadLeft(3) + " | " + texts.Get("lpApi.export.inflows") + " " + Money(b.Inflows) + " | " + texts.Get("lpApi.export.outflows") + " " + Money(b.Outflows) + " | " + texts.Get("lpApi.export.closing") + " " + Money(b.ClosingBalance) + " | " + texts.Get("lpApi.export.min_balance") + " " + Money(b.MinBalance);
            lines.AddRange(Wrap(scenario && horizon.Scenario is not null ? line + " | " + texts.Get("lpApi.export.scenario_closing") + " " + Money(horizon.Scenario.ClosingBalance) : line));
        }

        lines.Add(string.Empty);
        lines.Add(texts.Get("lpApi.report.indicators"));
        foreach (var row in ReportIndicatorRows.Build(overview.Indicators, texts))
        {
            lines.AddRange(Wrap(string.Join(" | ", row)));
        }

        lines.Add(string.Empty);
        lines.Add(texts.Get("lpApi.report.eba"));
        foreach (var section in report.Eba.Sections)
        {
            lines.AddRange(Wrap(texts.Get(section.TitleKey) + " [" + texts.Get("lpApi.status." + section.Status) + "]: " + texts.Get(section.SummaryKey, section.Params)));
        }

        lines.Add(string.Empty);
        lines.Add(texts.Get("lpApi.report.alerts"));
        if (overview.Alerts.Count == 0)
        {
            lines.Add(texts.Get("lpApi.report.no_alerts"));
        }

        foreach (var alert in overview.Alerts)
        {
            lines.AddRange(Wrap(texts.Get("lpApi.severity." + alert.Severity) + ": " + texts.Get(alert.TitleKey) + ". " + texts.Get(alert.MessageKey, ForecastWorkbookWriter.AlertValues(alert))));
        }

        return SimplePdfWriter.Write(Latin(texts.Get("lpApi.report.title")), [.. lines.Select(Latin)]);
    }

    private static string Money(string amount) =>
        decimal.Parse(amount, CultureInfo.InvariantCulture).ToString("#,##0.00", CultureInfo.InvariantCulture).Replace(',', '\'');

    private static string Latin(string text) => text.Replace('’', '\'').Replace('–', '-').Replace('—', '-').Replace('·', '|');

    private static IEnumerable<string> Wrap(string text)
    {
        var current = string.Empty;
        foreach (var word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            if (current.Length > 0 && current.Length + 1 + word.Length > LineWidth)
            {
                yield return current;
                current = word;
            }
            else
            {
                current = current.Length == 0 ? word : current + " " + word;
            }
        }

        if (current.Length > 0)
        {
            yield return current;
        }
    }
}
