// <copyright file="PrintHtmlWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.PrintDesigner;
using FatturaFacile.Application.Strategies.Swiss;

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>
/// Writes a template as a self contained HTML page. Every text is encoded, the only resources are data: images and a
/// content security policy forbids scripts and every remote load.
/// </summary>
public sealed class PrintHtmlWriter : IPrintBlockWriter
{
    /// <summary>The content security policy of the page.</summary>
    public const string ContentSecurityPolicy = "default-src 'none'; style-src 'unsafe-inline'; img-src data:";

    private static readonly string[] Sheets = ["A5", "Legal", "Letter"];
    private static readonly string[] Alignments = ["left", "center", "right", "justify"];
    private static readonly string[] Weights = ["400", "500", "600", "700", "normal", "bold"];
    private readonly StringBuilder _body = new();
    private readonly StringBuilder _block = new();
    private string _open = string.Empty;

    /// <inheritdoc/>
    public void Begin(string type, string id, JsonElement style)
    {
        _ = _block.Clear();
        var safeId = new string([.. id.Where(c => char.IsAsciiLetterOrDigit(c) || c is '_' or '-')]);
        _open = $"<section class=\"block block-{Encode(type)}\" data-block=\"{safeId}\"{Style(style)}>";
    }

    /// <inheritdoc/>
    public void End()
    {
        if (_block.Length > 0)
        {
            _ = _body.Append(_open).Append(_block).Append("</section>");
        }
    }

    /// <inheritdoc/>
    public void Header(PrintImage? logo, double logoHeight, string name, IReadOnlyList<string> lines)
    {
        _ = _block.Append("<table class=\"header\"><tr><td>");
        _ = logo is not null
            ? _block.Append(CultureInfo.InvariantCulture, $"<img src=\"{Embedded(logo)}\" alt=\"\" style=\"max-height:{logoHeight:0.#}mm;max-width:60mm\">")
            : _block.Append("<div class=\"company-name\">").Append(Encode(name)).Append("</div>");

        _ = _block.Append("</td><td class=\"right\"><strong>").Append(Encode(name)).Append("</strong><br>").Append(Join(lines)).Append("</td></tr></table>");
    }

    /// <inheritdoc/>
    public void Box(string title, IReadOnlyList<string> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        _ = _block.Append("<div class=\"box\"><div class=\"box-title\">").Append(Encode(title)).Append("</div>");
        if (lines.Count > 0)
        {
            _ = _block.Append("<strong>").Append(Encode(lines[0])).Append("</strong><br>").Append(Join(lines.Skip(1)));
        }

        _ = _block.Append("</div>");
    }

    /// <inheritdoc/>
    public void Rows(string? title, IReadOnlyList<PrintRow> items)
    {
        ArgumentNullException.ThrowIfNull(items);
        if (items.Count == 0)
        {
            return;
        }

        Title(title);
        _ = _block.Append("<table class=\"rows\">");
        foreach (var row in items)
        {
            _ = _block.Append(row.Strong ? "<tr class=\"strong\">" : "<tr>")
                .Append("<td class=\"muted\">").Append(Encode(row.Label)).Append("</td><td class=\"right\">").Append(Encode(row.Value)).Append("</td></tr>");
        }

        _ = _block.Append("</table>");
    }

    /// <inheritdoc/>
    public void Table(string? title, IReadOnlyList<PrintColumn> columns, IReadOnlyList<IReadOnlyList<string>> rows, PrintRow? footer, bool zebra)
    {
        ArgumentNullException.ThrowIfNull(columns);
        ArgumentNullException.ThrowIfNull(rows);
        Title(title);
        _ = _block.Append("<table class=\"lines\"><thead><tr>");
        foreach (var column in columns)
        {
            _ = _block.Append(column.Right ? "<th class=\"right\">" : "<th class=\"left\">").Append(Encode(column.Header)).Append("</th>");
        }

        _ = _block.Append("</tr></thead><tbody>");
        for (var index = 0; index < rows.Count; index++)
        {
            _ = _block.Append(zebra && int.IsOddInteger(index) ? "<tr class=\"zebra\">" : "<tr>");
            for (var column = 0; column < columns.Count; column++)
            {
                _ = _block.Append(columns[column].Right ? "<td class=\"right\">" : "<td class=\"left\">")
                    .Append(Encode(rows[index][column]).Replace("\n", "<br>", StringComparison.Ordinal)).Append("</td>");
            }

            _ = _block.Append("</tr>");
        }

        if (footer is not null)
        {
            _ = _block.Append(CultureInfo.InvariantCulture, $"<tr class=\"subtotal\"><td colspan=\"{Math.Max(1, columns.Count - 1)}\" class=\"right\">")
                .Append(Encode(footer.Label)).Append("</td><td class=\"right\">").Append(Encode(footer.Value)).Append("</td></tr>");
        }

        _ = _block.Append("</tbody></table>");
    }

    /// <inheritdoc/>
    public void Divider(double thickness) =>
        _ = _block.Append(CultureInfo.InvariantCulture, $"<hr style=\"border:0;border-top:{thickness:0.#}px solid var(--secondary);margin:6px 0\">");

    /// <inheritdoc/>
    public void Spacer(double millimetres) => _ = _block.Append(CultureInfo.InvariantCulture, $"<div style=\"height:{millimetres:0.#}mm\"></div>");

    /// <inheritdoc/>
    public void RichText(string html) => _ = _block.Append(html);

    /// <inheritdoc/>
    public void Footer(string text, string html, string branding, bool pageNumbers)
    {
        ArgumentNullException.ThrowIfNull(branding);
        _ = _block.Append("<div class=\"footer-text\">").Append(Encode(text)).Append(html);
        if (branding.Length > 0)
        {
            _ = _block.Append("<div>").Append(Encode(branding)).Append("</div>");
        }

        _ = _block.Append("</div>");
    }

    /// <inheritdoc/>
    public void QrSlip(PrintDocumentData data, bool scissors, bool pageBreak)
    {
        ArgumentNullException.ThrowIfNull(data);
        if (data.QrBill is not { } bill || data.QrModules is not { } modules)
        {
            return;
        }

        _ = _block.Append(pageBreak ? "<div class=\"qr-slip\" style=\"page-break-before:always\">" : "<div class=\"qr-slip\">");
        if (scissors)
        {
            _ = _block.Append("<div class=\"qr-cut\">\u2702</div>");
        }

        var svg = SwissQrBillSvgRenderer.Render(bill.Request, modules);
        _ = _block.Append("<img alt=\"\" style=\"width:210mm;height:105mm\" src=\"data:image/svg+xml;base64,")
            .Append(Convert.ToBase64String(Encoding.UTF8.GetBytes(svg))).Append("\"></div>");
    }

    /// <summary>Builds the page.</summary>
    /// <param name="layout">The template.</param>
    /// <param name="language">The language of the document.</param>
    /// <param name="title">The title of the page.</param>
    /// <returns>The HTML.</returns>
    public string Page(PrintTemplateLayout layout, string language, string title)
    {
        ArgumentNullException.ThrowIfNull(layout);
        var margins = PrintPageSetup.Margins(layout);
        var sheet = Sheets.Contains(layout.PageFormat, StringComparer.Ordinal) ? layout.PageFormat : "A4";
        var orientation = string.Equals(layout.Orientation, "landscape", StringComparison.Ordinal) ? "landscape" : "portrait";
        var body = Family(PrintJson.Text(layout.Fonts, "body"), "Helvetica, Arial, sans-serif");
        var heading = Family(PrintJson.Text(layout.Fonts, "heading"), body);
        var size = PrintJson.Clamped(layout.Fonts, "size", PrintPageSetup.DefaultFontSize, 6, 24);
        var primary = Color(layout.Palette, "primary", "#1d4ed8");
        var secondary = Color(layout.Palette, "secondary", "#cbd5e1");
        var accent = Color(layout.Palette, "accent", "#0f172a");
        var css = string.Create(
            CultureInfo.InvariantCulture,
            $"@page{{size:{sheet} {orientation};margin:{margins.Top:0.#}mm {margins.Right:0.#}mm {margins.Bottom:0.#}mm {margins.Left:0.#}mm}}:root{{--primary:{primary};--secondary:{secondary};--accent:{accent}}}body{{margin:0;font-family:{body};font-size:{size:0.#}pt;color:var(--accent);line-height:1.35}}h1,h2,h3,.company-name,.box-title{{font-family:{heading};color:var(--primary)}}");
        const string Base = "*{box-sizing:border-box}table{width:100%;border-collapse:collapse}td,th{vertical-align:top;padding:1.2mm 1.5mm}.left{text-align:left}.right{text-align:right}.muted{color:#64748b}.block{margin-bottom:4mm}.company-name{font-size:16pt;font-weight:700}.box{border:1px solid var(--secondary);border-radius:2mm;padding:3mm}.box-title{font-size:8pt;text-transform:uppercase;margin-bottom:1.5mm}table.lines th{background:var(--primary);color:#fff;font-size:8pt;text-transform:uppercase}table.lines td{border-bottom:1px solid var(--secondary)}table.lines tr.zebra td{background:#f8fafc}table.lines tr.subtotal td{font-weight:700;border-top:2px solid var(--primary)}table.rows{width:80mm;margin-left:auto}table.rows tr.strong td{font-weight:700;border-top:2px solid var(--primary)}.footer-text{font-size:8pt;color:#64748b;text-align:center}.qr-slip{width:210mm;height:105mm;position:relative}.qr-cut{position:absolute;top:-4mm;left:5mm}";
        return $"<!DOCTYPE html><html lang=\"{Encode(language)}\"><head><meta charset=\"utf-8\"><meta http-equiv=\"Content-Security-Policy\" content=\"{ContentSecurityPolicy}\"><title>{Encode(title)}</title><style>{css}{Base}{PrintHtmlSanitizer.Css(layout.CustomCss ?? string.Empty)}</style></head><body>{_body}</body></html>";
    }

    private static string Encode(string text) => WebUtility.HtmlEncode(text);

    private static string Join(IEnumerable<string> lines) => string.Join("<br>", lines.Select(Encode));

    private static string Embedded(PrintImage image)
    {
        var type = Path.GetExtension(image.Name).ToUpperInvariant() switch
        {
            ".JPG" or ".JPEG" => "jpeg",
            ".GIF" => "gif",
            ".SVG" => "svg+xml",
            _ => "png",
        };
        return "data:image/" + type + ";base64," + Convert.ToBase64String(image.Content.Span);
    }

    private static string Color(JsonElement palette, string name, string fallback) =>
        PrintTemplateRules.IsColor(PrintJson.Text(palette, name)) ? PrintJson.Text(palette, name) : fallback;

    private static string Family(string name, string fallback) => PrintTemplateRules.IsFont(name) ? "\"" + name + "\", " + fallback : fallback;

    private static string Style(JsonElement settings)
    {
        var css = new List<string>();
        foreach (var (key, property, unit) in new[] { ("padding", "padding", "mm"), ("margin", "margin", "mm"), ("font_size", "font-size", "pt"), ("border_radius", "border-radius", "mm") })
        {
            if (PrintJson.Number(settings, key) is { } number)
            {
                css.Add(string.Create(CultureInfo.InvariantCulture, $"{property}:{Math.Clamp(number, 0, 100):0.##}{unit}"));
            }
        }

        if (Alignments.Contains(PrintJson.Text(settings, "align"), StringComparer.Ordinal))
        {
            css.Add("text-align:" + PrintJson.Text(settings, "align"));
        }

        if (Weights.Contains(PrintJson.Text(settings, "font_weight"), StringComparer.Ordinal))
        {
            css.Add("font-weight:" + PrintJson.Text(settings, "font_weight"));
        }

        foreach (var (key, property) in new[] { ("background", "background-color"), ("color", "color") })
        {
            if (PrintTemplateRules.IsColor(PrintJson.Text(settings, key)))
            {
                css.Add(property + ":" + PrintJson.Text(settings, key));
            }
        }

        if (PrintJson.Number(settings, "border_width") is { } width)
        {
            css.Add(string.Create(CultureInfo.InvariantCulture, $"border:{Math.Clamp(width, 0, 20):0.##}px solid {Color(settings, "border_color", "var(--secondary)")}"));
        }

        return css.Count == 0 ? string.Empty : " style=\"" + Encode(string.Join(';', css)) + "\"";
    }

    private void Title(string? heading)
    {
        if (heading is not null)
        {
            _ = _block.Append("<div class=\"box-title\">").Append(Encode(heading)).Append("</div>");
        }
    }
}
