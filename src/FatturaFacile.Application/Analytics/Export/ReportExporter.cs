// <copyright file="ReportExporter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Analytics.Pivot;
using FatturaFacile.Application.Analytics.Semantic;
using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Application.Common.Interfaces;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.VatCompliance;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.Application.Analytics.Export;

/// <summary>Produces the file of a flat or pivot report and records it in the audit ledger.</summary>
/// <param name="engine">The report engine.</param>
/// <param name="catalog">The datasets.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="pdf">The PDF renderer.</param>
/// <param name="audit">The audit ledger.</param>
public sealed partial class ReportExporter(
    ReportEngine engine,
    SemanticCatalog catalog,
    ITenantCalendar calendar,
    ITabularPdfRenderer pdf,
    IAuditLedger audit)
{
    /// <summary>The most rows of a PDF.</summary>
    public const int MaxPdfRows = 2000;

    [GeneratedRegex("[^a-z0-9]+", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Separators { get; }

    /// <summary>Exports a report.</summary>
    /// <param name="request">What to export.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    public Task<AnalyticsExport> ExportAsync(ExportRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ExportCoreAsync(request, cancellationToken);
    }

    private static string Slug(string name)
    {
        var plain = new string([.. name.Normalize(NormalizationForm.FormD).Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)]);
        var slug = Separators.Replace(plain.ToLowerInvariant(), "-").Trim('-');
        return slug.Length == 0 ? "report" : slug;
    }

    private async Task<AnalyticsExport> ExportCoreAsync(ExportRequest request, CancellationToken cancellationToken)
    {
        var locale = request.Locale is null ? null : LocaleCode.ResolveBestMatch(request.Locale);
        var words = await WordsAsync(locale, cancellationToken).ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var table = await TableAsync(request, locale, words, today, cancellationToken).ConfigureAwait(false);
        var regional = request.Locale is null ? null : new RegionalFormat(request.Locale);
        var truncated = table.Truncated;
        var extension = request.Format;
        byte[] content;
        switch (request.Format)
        {
            case ExportFormats.Xlsx:
                content = ReportFileWriter.Xlsx(table, regional is not null, words);
                break;
            case ExportFormats.Json:
                content = ReportFileWriter.Json(table, request.Plan.Dataset.Key);
                break;
            case ExportFormats.Pdf:
                truncated |= table.Rows.Count > MaxPdfRows;
                content = await PdfAsync(request, table, regional ?? new RegionalFormat("it-CH"), words, cancellationToken).ConfigureAwait(false);
                break;
            default:
                extension = ExportFormats.Csv;
                content = ReportFileWriter.Csv(table, regional, string.Equals(request.Format, ExportFormats.ExcelCsv, StringComparison.Ordinal), words);
                break;
        }

        await audit.AppendAsync(
            new AppendAuditEntry(
                "analytics",
                "ANALYTICS_REPORT_EXPORTED",
                "analytics_report",
                request.ReportId?.ToString("D") ?? request.Plan.Dataset.Key,
                After: new Dictionary<string, object?>(StringComparer.Ordinal)
                {
                    ["dataset"] = request.Plan.Dataset.Key,
                    ["spec"] = request.Plan.Spec.ToJson(),
                    ["format"] = request.Format,
                    ["locale"] = request.Locale,
                    ["row_count"] = table.Rows.Count,
                    ["truncated"] = truncated,
                    ["designed_report_id"] = request.ReportId?.ToString("D"),
                }),
            cancellationToken).ConfigureAwait(false);

        var stamp = today.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
        return new AnalyticsExport($"{Slug(request.Name ?? request.Plan.Dataset.Key)}-{stamp}.{extension}", content, truncated, table.Rows.Count);
    }

    private async Task<ExportTable> TableAsync(ExportRequest request, LocaleCode? locale, ExportWords words, DateOnly today, CancellationToken cancellationToken)
    {
        var plan = request.Plan;
        if (plan.Pivot is { } pivot)
        {
            var dataset = await catalog.LocalizeAsync(plan.Dataset, locale, cancellationToken).ConfigureAwait(false);
            var input = new PivotInput(plan.Source, dataset, plan.Spec, pivot, plan.Calculated, today);
            var matrix = await PivotService.ExecuteAsync(input, cancellationToken).ConfigureAwait(false);
            return PivotTableFlattener.Flatten(matrix, words);
        }

        var table = await engine.TableAsync(plan.Dataset.Key, plan.Spec, locale, cancellationToken).ConfigureAwait(false);
        return new ExportTable(
            [.. table.Columns.Select(c => new ExportColumn(c.Key, c.Label, c.Kind, c.Type, c.Unit, c.Additive == true))],
            table.Rows,
            table.Truncated);
    }

    private Task<byte[]> PdfAsync(ExportRequest request, ExportTable table, RegionalFormat regional, ExportWords words, CancellationToken cancellationToken)
    {
        var document = new TabularPdfDocument(
            request.Name ?? request.Plan.Dataset.Label,
            request.Plan.Dataset.Label,
            [.. table.Columns.Select(c => c.Label)],
            [.. table.Rows.Take(MaxPdfRows).Select(row => (IReadOnlyList<string>)[.. table.Columns.Select(c => regional.Text(row.GetValueOrDefault(c.Key), c, words.Yes, words.No))])],
            []);
        return pdf.RenderAsync(document, 1, cancellationToken);
    }

    private async Task<ExportWords> WordsAsync(LocaleCode? locale, CancellationToken cancellationToken)
    {
        Task<string> Word(string key, string fallback) => catalog.TextAsync("word." + key, fallback, locale, cancellationToken);

        return new ExportWords(
            await Word("total", "Total").ConfigureAwait(false),
            await Word("subtotal", "Subtotal").ConfigureAwait(false),
            await Word("grand_total", "Grand total").ConfigureAwait(false),
            await Word("yes", "Yes").ConfigureAwait(false),
            await Word("no", "No").ConfigureAwait(false));
    }
}
