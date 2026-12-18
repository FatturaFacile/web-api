// <copyright file="AttReportRenderer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.HumanResources.TimeReports;
using FatturaFacile.Domain.Attendance;

namespace FatturaFacile.Application.Attendance;

/// <summary>
/// Writes an inspection report as CSV, Excel, JSON or PDF. The title, the legal basis and the column headings come from the translations
/// of the language of the request.
/// </summary>
/// <param name="translator">The translator.</param>
public sealed class AttReportRenderer(ITranslator translator)
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    /// <summary>Writes a report.</summary>
    /// <param name="report">The report.</param>
    /// <param name="format">The format, one of <see cref="AttReportKinds.Formats"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    public Task<TimeExportFile> RenderAsync(AttReport report, string format, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(report);
        ArgumentNullException.ThrowIfNull(format);
        return RenderCoreAsync(report, format, cancellationToken);
    }

    private static TimeExportFile Pack(string fileName, string contentType, byte[] content) => new(fileName, contentType, content);

    private static string BaseName(AttReport report) => report.Kind switch
    {
        AttReportKinds.Lul => "lul-monthly-matrix-" + report.Month,
        AttReportKinds.Seco => $"seco-oll1-audit-{report.From}_{report.To}",
        _ => (string.Equals(report.Jurisdiction, AttJurisdictions.Switzerland, StringComparison.Ordinal) ? "seco-arg-audit-" : "lul-audit-") + report.From + "_" + report.To,
    };

    private static string Humanize(string column)
    {
        var words = column.Replace('_', ' ');
        return string.Concat(char.ToUpperInvariant(words[0]).ToString(), words.AsSpan(1));
    }

    private static string Json(AttReport report, string title)
    {
        var body = new Dictionary<string, object?>(StringComparer.Ordinal);
        if (string.Equals(report.Kind, AttReportKinds.Audit, StringComparison.Ordinal))
        {
            body["report"] = string.Equals(report.Jurisdiction, AttJurisdictions.Switzerland, StringComparison.Ordinal) ? "seco_arg" : "lul_dlgs66";
            body["title"] = title;
        }
        else
        {
            body["report"] = report.Kind;
        }

        body["jurisdiction"] = report.Jurisdiction;
        if (report.Month is not null)
        {
            body["month"] = report.Month;
        }

        body["from"] = report.From;
        body["to"] = report.To;
        body["generated_at"] = report.GeneratedAt;
        body["columns"] = report.Columns;
        body["rows"] = report.Rows;
        foreach (var extra in report.Extras)
        {
            body[extra.Key] = extra.Value;
        }

        return JsonSerializer.Serialize(body, JsonOptions);
    }

    private async Task<string> LabelAsync(string key, string fallback, CancellationToken cancellationToken) =>
        await translator.TranslateAsync(key, locale: null, parameters: null, cancellationToken).ConfigureAwait(false) ?? fallback;

    private async Task<TimeExportFile> RenderCoreAsync(AttReport report, string format, CancellationToken cancellationToken)
    {
        var name = BaseName(report);
        var title = await LabelAsync("att.export.title." + report.Jurisdiction, report.Jurisdiction + " working time audit", cancellationToken).ConfigureAwait(false);
        switch (format)
        {
            case AttReportKinds.Json:
                return Pack(name + ".json", "application/json", System.Text.Encoding.UTF8.GetBytes(Json(report, title)));
            case AttReportKinds.Csv:
            case AttReportKinds.Xlsx:
            case AttReportKinds.Pdf:
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(format), format, "The format is not supported.");
        }

        var headings = new List<string>();
        foreach (var column in report.Columns)
        {
            headings.Add(await LabelAsync("att.export.columns." + column, Humanize(column), cancellationToken).ConfigureAwait(false));
        }

        if (string.Equals(format, AttReportKinds.Csv, StringComparison.Ordinal))
        {
            return Pack(name + ".csv", "text/csv; charset=UTF-8", AttCsvWriter.Write(headings, report.Columns, report.Rows));
        }

        if (string.Equals(format, AttReportKinds.Xlsx, StringComparison.Ordinal))
        {
            return Pack(name + ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", AttXlsxWriter.Write(headings, report.Columns, report.Rows));
        }

        var basis = await LabelAsync("att.export.legal_basis." + report.Jurisdiction, string.Empty, cancellationToken).ConfigureAwait(false);
        var period = await LabelAsync("att.export.period", "Period", cancellationToken).ConfigureAwait(false);
        var generated = await LabelAsync("att.export.generated", "Generated", cancellationToken).ConfigureAwait(false);
        var count = await LabelAsync("att.export.rows", "Rows", cancellationToken).ConfigureAwait(false);
        List<string> info =
        [
            .. basis.Length == 0 ? [] : new[] { basis },
            string.Create(CultureInfo.InvariantCulture, $"{period}: {report.From} - {report.To}   {generated}: {report.GeneratedAt}   {count}: {report.Rows.Count}"),
        ];
        return Pack(name + ".pdf", "application/pdf", AttPdfWriter.Write(title, info, headings, report.Columns, report.Rows));
    }
}
