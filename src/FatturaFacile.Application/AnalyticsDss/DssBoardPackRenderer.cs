// <copyright file="DssBoardPackRenderer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>Renders the board pack as PDF or XLSX. Text cells are protected against formula injection.</summary>
/// <param name="translator">The translator.</param>
public sealed class DssBoardPackRenderer(ITranslator translator)
{
    private const int SheetNameLimit = 31;
    private const int RankedRows = 5;
    private const string XlsxMime = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    private static readonly char[] ForbiddenInSheetName = ['[', ']', ':', '*', '?', '/', '\\'];

    private static readonly string[] FixedKeys =
    [
        "title", "period", "currency", "scorecard", "kpi", "value", "comparison", "alerts", "no_alerts", "alert", "severity", "ebitda_bridge", "step",
        "cumulative", "profitability", "entity", "net_revenue", "gross_margin", "net_operating_profit", "generated", "dimension_customer",
    ];

    /// <summary>Renders the file.</summary>
    /// <param name="content">The content.</param>
    /// <param name="format">pdf or xlsx.</param>
    /// <param name="locale">The language.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    internal async Task<DssBoardPackFile> RenderAsync(DssBoardPackContent content, string format, LocaleCode locale, CancellationToken cancellationToken)
    {
        var keys = FixedKeys
            .Concat(Kpis(content).Select(k => "kpi_" + k.Key))
            .Concat(content.Overview.Alerts.Select(a => "alert_" + a.Code))
            .Concat(content.Bridge.EbitdaBridge.Select(s => "step_" + s.Key));
        var labels = await DssBoardPackLabels.LoadAsync(translator, locale, keys, cancellationToken).ConfigureAwait(false);
        var isXlsx = string.Equals(format, DssVocabulary.Xlsx, StringComparison.Ordinal);
        var name = string.Create(
            CultureInfo.InvariantCulture,
            $"board-pack-{content.Overview.Meta.Period.To:yyyy-MM-dd}-{(string.Equals(content.Overview.Meta.Currency, DssVocabulary.Chf, StringComparison.Ordinal) ? "chf" : "eur")}.{(isXlsx ? DssVocabulary.Xlsx : DssVocabulary.Pdf)}");

        return isXlsx
            ? new DssBoardPackFile(name, XlsxMime, Xlsx(content, labels))
            : new DssBoardPackFile(name, "application/pdf", Pdf(content, labels));
    }

    private static IEnumerable<DssKpiDto> Kpis(DssBoardPackContent content) =>
        content.Overview.Scorecard.Financial.Concat(content.Overview.Scorecard.Customer).Concat(content.Overview.Scorecard.Efficiency);

    private static string Number(decimal? value) => value is { } number ? number.ToString("0.00", CultureInfo.InvariantCulture) : "-";

    private static byte[] Pdf(DssBoardPackContent content, DssBoardPackLabels labels)
    {
        var meta = content.Overview.Meta;
        List<string> lines =
        [
            content.TenantName,
            string.Create(CultureInfo.InvariantCulture, $"{labels["period"]}: {meta.Period.From:yyyy-MM-dd} - {meta.Period.To:yyyy-MM-dd}"),
            $"{labels["currency"]}: {meta.Currency}",
            string.Empty,
            labels["scorecard"],
            $"{labels["kpi"]} | {labels["value"]} | {labels["comparison"]} | %",
        ];
        lines.AddRange(Kpis(content).Select(k => $"{labels["kpi_" + k.Key]} | {Number(k.Value)} | {Number(k.ComparisonValue)} | {Number(k.DeltaPct)}"));
        lines.AddRange([string.Empty, labels["alerts"]]);
        lines.AddRange(content.Overview.Alerts.Count == 0
            ? [labels["no_alerts"]]
            : content.Overview.Alerts.Select(a => $"{a.Severity}: {labels["alert_" + a.Code]} ({Number(a.Value)})"));
        lines.AddRange([string.Empty, labels["ebitda_bridge"], $"{labels["step"]} | {labels["value"]} | {labels["cumulative"]}"]);
        lines.AddRange(content.Bridge.EbitdaBridge.Select(s => $"{labels["step_" + s.Key]} | {Number(s.Value)} | {Number(s.Cumulative)}"));
        lines.AddRange(
        [
            string.Empty,
            labels["profitability"].Replace(":dimension", labels["dimension_customer"], StringComparison.Ordinal),
            $"{labels["entity"]} | {labels["net_revenue"]} | {labels["gross_margin"]} | {labels["net_operating_profit"]}",
        ]);
        var rows = content.Customers.Rows;
        var shown = rows.Take(RankedRows).Concat(rows.Skip(RankedRows).TakeLast(RankedRows));
        lines.AddRange(shown.Select(r => $"{r.Label} | {Number(r.NetRevenue)} | {Number(r.GrossMargin)} | {Number(r.NetOperatingProfit)}"));
        lines.AddRange([string.Empty, string.Create(CultureInfo.InvariantCulture, $"{labels["generated"]}: {content.GeneratedOn:yyyy-MM-dd}")]);

        return SimplePdfWriter.Write(labels["title"], lines);
    }

    private static byte[] Xlsx(DssBoardPackContent content, DssBoardPackLabels labels)
    {
        static object? Text(string value) => LedgerAccountsExporter.Neutralize(value);
        var profitability = labels["profitability"].Replace(":dimension", labels["dimension_customer"], StringComparison.Ordinal);

        return new XlsxWorkbookWriter()
            .AddSheet(
                Sheet(labels["scorecard"]),
                [labels["kpi"], labels["value"], labels["comparison"], "Delta", "Delta %"],
                [.. Kpis(content).Select(k => (IReadOnlyList<object?>)[Text(labels["kpi_" + k.Key]), k.Value, k.ComparisonValue, k.Delta, k.DeltaPct])])
            .AddSheet(
                Sheet(labels["alerts"]),
                [labels["alert"], labels["severity"], labels["value"]],
                [.. content.Overview.Alerts.Select(a => (IReadOnlyList<object?>)[Text(labels["alert_" + a.Code]), Text(a.Severity), a.Value])])
            .AddSheet(
                Sheet(labels["ebitda_bridge"]),
                [labels["step"], labels["value"], labels["cumulative"]],
                [.. content.Bridge.EbitdaBridge.Select(s => (IReadOnlyList<object?>)[Text(labels["step_" + s.Key]), s.Value, s.Cumulative])])
            .AddSheet(
                Sheet(profitability),
                [labels["entity"], labels["net_revenue"], labels["gross_margin"], "CM I", "CM II", "EBITDA", labels["net_operating_profit"], "%"],
                [.. content.Customers.Rows.Select(r => (IReadOnlyList<object?>)[Text(r.Label), r.NetRevenue, r.GrossMargin, r.ContributionMarginOne, r.ContributionMarginTwo, r.Ebitda, r.NetOperatingProfit, r.NetMarginPct])])
            .ToArray();
    }

    private static string Sheet(string name)
    {
        var clean = string.Concat(name.Split(ForbiddenInSheetName));
        return clean.Length <= SheetNameLimit ? clean : clean[..SheetNameLimit];
    }
}
