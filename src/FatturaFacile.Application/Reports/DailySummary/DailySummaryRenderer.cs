// <copyright file="DailySummaryRenderer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Reports;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.Application.Reports.DailySummary;

/// <summary>
/// Renders the ERP daily summary as the HTML and the plain text of the report mail: the branding of the company, a greeting
/// and one block per section, with the labels in the language of the report. Every value is encoded; the custom header and
/// footer HTML are the company's own branding and are inserted as written.
/// </summary>
/// <param name="translator">The translator.</param>
public sealed class DailySummaryRenderer(ITranslator translator)
{
    /// <summary>Renders the summary.</summary>
    /// <param name="summary">The summary.</param>
    /// <param name="settings">The settings of the company.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The HTML and the plain text.</returns>
    public Task<DailySummaryRendering> RenderAsync(DailySummaryDto summary, TenantReportSetting settings, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(summary);
        ArgumentNullException.ThrowIfNull(settings);
        return RenderCoreAsync(summary, settings, cancellationToken);
    }

    private static string Humanize(string key) =>
        CultureInfo.InvariantCulture.TextInfo.ToTitleCase(key.Replace('_', ' '));

    private static List<KeyValuePair<string, string>> Rows(object? section)
    {
        var rows = new List<KeyValuePair<string, string>>();
        var element = JsonSerializer.SerializeToElement(section);
        if (element.ValueKind == JsonValueKind.Object)
        {
            using var properties = element.EnumerateObject();
            foreach (var property in properties)
            {
                rows.Add(new KeyValuePair<string, string>(Humanize(property.Name), property.Value.ValueKind == JsonValueKind.String ? property.Value.GetString()! : property.Value.ToString()));
            }
        }

        return rows;
    }

    private async Task<string> TextAsync(string key, string fallback, LocaleCode? locale, IReadOnlyDictionary<string, object?>? parameters, CancellationToken cancellationToken) =>
        await translator.TranslateAsync(key, locale, parameters, cancellationToken).ConfigureAwait(false) ?? fallback;

    private async Task<DailySummaryRendering> RenderCoreAsync(DailySummaryDto summary, TenantReportSetting settings, CancellationToken cancellationToken)
    {
        _ = LocaleCode.TryParse(summary.Locale, out var locale);
        var title = await TextAsync("reports.email.title", "ERP daily summary", locale, parameters: null, cancellationToken).ConfigureAwait(false);
        var greeting = await TextAsync("reports.email.greeting", "Hello " + summary.User.Name + ",", locale, parameters: new Dictionary<string, object?>(StringComparer.Ordinal) { ["name"] = summary.User.Name }, cancellationToken).ConfigureAwait(false);
        var unavailable = await TextAsync("reports.email.section_unavailable", "No data available for this section.", locale, parameters: null, cancellationToken).ConfigureAwait(false);

        var html = new StringBuilder();
        var text = new StringBuilder();
        _ = html.Append("<!DOCTYPE html><html lang=\"").Append(WebUtility.HtmlEncode(summary.Locale)).Append("\"><head><meta charset=\"utf-8\"><title>")
            .Append(WebUtility.HtmlEncode(title)).Append("</title></head><body style=\"margin:0;background:#f5f5f5;font-family:Arial,Helvetica,sans-serif;color:#222\">")
            .Append("<div style=\"max-width:640px;margin:0 auto;background:#fff\">")
            .Append("<div style=\"background:").Append(WebUtility.HtmlEncode(settings.PrimaryColor)).Append(";color:#fff;padding:16px 24px\"><h1 style=\"margin:0;font-size:20px\">")
            .Append(WebUtility.HtmlEncode(title)).Append(" - ").Append(WebUtility.HtmlEncode(summary.Tenant.Name)).Append("</h1><p style=\"margin:4px 0 0\">")
            .Append(WebUtility.HtmlEncode(summary.ReportDate)).Append("</p></div>");
        if (settings.CustomHeaderHtml is not null)
        {
            _ = html.Append(settings.CustomHeaderHtml);
        }

        _ = html.Append("<div style=\"padding:16px 24px\"><p>").Append(WebUtility.HtmlEncode(greeting)).Append("</p>");
        _ = text.Append(title).Append(" - ").AppendLine(summary.Tenant.Name).AppendLine(summary.ReportDate).AppendLine().AppendLine(greeting);

        foreach (var module in summary.EnabledModules)
        {
            var label = await TextAsync("reports.modules." + module, Humanize(module), locale, parameters: null, cancellationToken).ConfigureAwait(false);
            _ = html.Append("<h2 style=\"font-size:16px;color:").Append(WebUtility.HtmlEncode(settings.SecondaryColor)).Append("\">").Append(WebUtility.HtmlEncode(label)).Append("</h2>");
            _ = text.AppendLine().AppendLine(label);
            var rows = Rows(summary.Sections.GetValueOrDefault(module))
                .Where(row => !string.Equals(row.Key, "Available", StringComparison.Ordinal)).ToList();
            if (rows.Count == 0)
            {
                _ = html.Append("<p style=\"color:#888\">").Append(WebUtility.HtmlEncode(unavailable)).Append("</p>");
                _ = text.Append("  ").AppendLine(unavailable);
                continue;
            }

            _ = html.Append("<table style=\"width:100%;border-collapse:collapse\">");
            foreach (var (name, value) in rows)
            {
                _ = html.Append("<tr><td style=\"padding:4px 0;color:#555\">").Append(WebUtility.HtmlEncode(name)).Append("</td><td style=\"padding:4px 0;text-align:right\">")
                    .Append(WebUtility.HtmlEncode(value)).Append("</td></tr>");
                _ = text.Append("  ").Append(name).Append(": ").AppendLine(value);
            }

            _ = html.Append("</table>");
        }

        _ = html.Append("</div>");
        if (settings.CustomFooterHtml is not null)
        {
            _ = html.Append(settings.CustomFooterHtml);
        }

        _ = html.Append("</div></body></html>");
        return new DailySummaryRendering(html.ToString(), text.ToString());
    }
}
