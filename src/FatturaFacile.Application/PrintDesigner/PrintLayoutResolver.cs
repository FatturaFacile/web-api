// <copyright file="PrintLayoutResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using FatturaFacile.Domain.PrintDesigner;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>
/// Resolves a template against the data of a document: placeholders are replaced, conditional elements are dropped, tables flow over as many pages as
/// the lines need (the header repeats), and the elements marked to repeat (footer region, repeat "all") are drawn on every page.
/// </summary>
public static partial class PrintLayoutResolver
{
    private const double TopMarginMm = PrintTablePlan.TopMarginMm;
    private const double BottomMarginMm = 10d;
    private const double RowHeightMm = PrintTablePlan.RowHeightMm;
    private const double AfterTableGapMm = 2d;
    private const double FitToleranceMm = 0.01d;
    private const string TotalKey = "Line.Total";
    private const string CarriedForwardKey = "Caption.CarriedForward";
    private const string BroughtForwardKey = "Caption.BroughtForward";
    private const double CellGapMm = 2d;
    private const double DefaultFontPt = 10d;
    private const double LineSpacing = 1.2d;
    private const double PointsPerMm = 72d / 25.4d;
    private const double AverageGlyphWidth = 0.5d;
    private const string Table = "table";

    [GeneratedRegex(@"<br\s*/?>|</p>|</div>|</li>", RegexOptions.IgnoreCase, matchTimeoutMilliseconds: 1000)]
    private static partial Regex LineBreaks { get; }

    [GeneratedRegex(@"<[^>]+>", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Tags { get; }

    /// <summary>Resolves a template.</summary>
    /// <param name="draft">The template content.</param>
    /// <param name="data">The data of the document.</param>
    /// <returns>The sheet and the primitives of every page.</returns>
    public static PrintRenderModel Resolve(PrintTemplateDraft draft, PrintRenderData data)
    {
        ArgumentNullException.ThrowIfNull(draft);
        ArgumentNullException.ThrowIfNull(data);
        var geometry = draft.Geometry;
        var limit = geometry.Height - BottomMarginMm - ReservedBottomMm(draft.Zones);
        var elements = VisibleElements(PrintLayoutWalker.Flatten(draft.Layout), data.Values);
        var plans = elements.Where(IsTable).Select(element => (Element: element, Plan: Plan(element, data, limit))).ToList();
        var flow = AfterTable(elements, plans, limit);
        var pageCount = Math.Max(Math.Max(1, plans.Select(plan => plan.Plan.Pages.Count).DefaultIfEmpty(1).Max()), flow.Page + 1);
        var pages = Enumerable.Range(0, pageCount).Select(_ => new List<PrintPrimitive>()).ToList();
        var pageValues = Enumerable.Range(0, pageCount).Select(index => PageValues(data.Values, index + 1, pageCount)).ToList();
        foreach (var element in elements)
        {
            if (IsTable(element))
            {
                DrawTable(element, data, plans.Find(plan => ReferenceEquals(plan.Element, element)).Plan, pageValues[0], pages);
            }
            else if (flow.Members.Contains(element))
            {
                Draw(element with { AbsoluteY = element.AbsoluteY + flow.Shift }, pageValues[flow.Page], data, pages[flow.Page]);
            }
            else if (Repeats(element))
            {
                for (var index = 0; index < pageCount; index++)
                {
                    Draw(element, pageValues[index], data, pages[index]);
                }
            }
            else if (OnLastPage(element))
            {
                Draw(element, pageValues[^1], data, pages[^1]);
            }
            else
            {
                Draw(element, pageValues[0], data, pages[0]);
            }
        }

        return new PrintRenderModel(geometry, data.Language, [.. pages.Cast<IReadOnlyList<PrintPrimitive>>()])
        {
            Images = data.Images,
            Attachments = data.Attachments,
            QrBill = data.QrBill,
        };
    }

    private static PrintTablePlan Plan(PrintLayoutElement element, PrintRenderData data, double limit)
    {
        var carry = !CarryDisabled(element) && Columns(element, data.Values).Exists(column => string.Equals(column.Key, TotalKey, StringComparison.Ordinal));
        return PrintTablePlan.Create(element.AbsoluteY, data.Lines.Count, limit - Reserve(element), carry);
    }

    private static bool CarryDisabled(PrintLayoutElement element) =>
        PrintLayoutJson.Get(element.Raw, Table) is { } table && PrintLayoutJson.Get(table, "carry_forward") is { ValueKind: System.Text.Json.JsonValueKind.False };

    /// <summary>
    /// Places the elements marked flow "after_table": the block keeps its internal layout and is moved under the last row of the table that ends lowest,
    /// on the page where that table ends, or on a new page when it does not fit above the bottom limit.
    /// </summary>
    /// <param name="elements">The visible elements.</param>
    /// <param name="plans">The plans of the tables.</param>
    /// <param name="limit">The lowest position a block may reach.</param>
    /// <returns>The block, or <see cref="PrintAfterTableFlow.None"/> when no element flows or there is no table to follow.</returns>
    private static PrintAfterTableFlow AfterTable(List<PrintLayoutElement> elements, List<(PrintLayoutElement Element, PrintTablePlan Plan)> plans, double limit)
    {
        var anchor = plans
            .Where(plan => Columns(plan.Element, new Dictionary<string, string>(StringComparer.Ordinal)).Count > 0)
            .OrderBy(plan => plan.Plan.Pages.Count)
            .ThenBy(plan => plan.Plan.EndY)
            .Select(plan => plan.Plan)
            .LastOrDefault();
        var byId = new Dictionary<string, PrintLayoutElement>(StringComparer.Ordinal);
        foreach (var element in elements.Where(element => element.Id.Length > 0))
        {
            _ = byId.TryAdd(element.Id, element);
        }

        var members = elements.Where(element => !IsTable(element) && FlowsAfterTable(element, byId)).ToList();
        if (anchor is null || members.Count == 0)
        {
            return PrintAfterTableFlow.None;
        }

        var baseline = members.Min(member => member.AbsoluteY);
        var height = members.Max(member => member.AbsoluteY + member.Height) - baseline;
        var start = anchor.EndY + AfterTableGapMm;
        var fits = start + height <= limit + FitToleranceMm;
        return new PrintAfterTableFlow(members, anchor.Pages.Count - (fits ? 1 : 0), (fits ? start : TopMarginMm) - baseline);
    }

    private static bool FlowsAfterTable(PrintLayoutElement element, Dictionary<string, PrintLayoutElement> byId)
    {
        var current = element;
        for (var depth = 0; depth < PrintLayoutSchemaValidator.MaxDepth + 1; depth++)
        {
            if (string.Equals(PrintLayoutJson.GetText(current.Raw, "flow"), "after_table", StringComparison.Ordinal))
            {
                return true;
            }

            if (current.ParentId is null || !byId.TryGetValue(current.ParentId, out var parent))
            {
                return false;
            }

            current = parent;
        }

        return false;
    }

    private static bool OnLastPage(PrintLayoutElement element) =>
        string.Equals(PrintLayoutJson.GetText(element.Raw, "repeat"), "last", StringComparison.Ordinal);

    private static double Reserve(PrintLayoutElement element) =>
        PrintLayoutJson.Get(element.Raw, Table) is { } table && PrintLayoutJson.GetNumber(table, "reserve_bottom_mm") is > 0d and var reserve ? reserve : 0d;

    private static bool IsTable(PrintLayoutElement element) => string.Equals(element.Type, Table, StringComparison.Ordinal);

    private static bool Repeats(PrintLayoutElement element) =>
        string.Equals(PrintLayoutJson.GetText(element.Raw, "repeat"), "all", StringComparison.Ordinal)
        || string.Equals(PrintLayoutJson.GetText(element.Raw, "region"), "footer", StringComparison.Ordinal)
        || string.Equals(element.Type, "page_number", StringComparison.Ordinal);

    private static double ReservedBottomMm(IReadOnlyList<PrintZoneSpec> zones) => zones.Select(zone => zone.Type switch
    {
        PrintZoneTypes.SwissQrBill => PrintZoneTypes.QrBillHeightMm,
        PrintZoneTypes.ItalianCourtesyFooter => PrintZoneTypes.CourtesyFooterHeightMm,
        _ => 0d,
    }).DefaultIfEmpty(0d).Max();

    private static Dictionary<string, string> PageValues(IReadOnlyDictionary<string, string> values, int number, int total)
    {
        return new Dictionary<string, string>(values, StringComparer.Ordinal)
        {
            ["Page.Number"] = number.ToString(CultureInfo.InvariantCulture),
            ["Page.Total"] = total.ToString(CultureInfo.InvariantCulture),
        };
    }

    private static List<PrintLayoutElement> VisibleElements(IReadOnlyList<PrintLayoutElement> elements, IReadOnlyDictionary<string, string> values)
    {
        var hidden = new HashSet<string>(StringComparer.Ordinal);
        var visible = new List<PrintLayoutElement>();
        foreach (var element in elements)
        {
            var show = !(element.ParentId is { } parent && hidden.Contains(parent))
                && PrintVisibility.IsVisible(PrintLayoutJson.GetString(element.Raw, "visible_if"), values);
            if (show)
            {
                visible.Add(element);
            }
            else
            {
                _ = hidden.Add(element.Id);
            }
        }

        return visible;
    }

    private static void DrawTable(PrintLayoutElement element, PrintRenderData data, PrintTablePlan plan, IReadOnlyDictionary<string, string> values, List<List<PrintPrimitive>> pages)
    {
        var columns = Columns(element, values);
        var size = FontSize(element);
        var running = 0m;
        for (var page = 0; page < plan.Pages.Count; page++)
        {
            var slice = plan.Pages[page];
            var top = page == 0 ? element.AbsoluteY : TopMarginMm;
            var offset = slice.BroughtForward ? 2 : 1;
            DrawTableHeader(columns, element, top, size, pages[page]);
            if (slice.BroughtForward)
            {
                DrawCarry(columns, element, values.GetValueOrDefault(BroughtForwardKey, "Brought forward"), running, top + RowHeightMm, size, pages[page]);
            }

            for (var row = 0; row < slice.RowCount; row++)
            {
                var line = data.Lines[slice.FirstRow + row];
                DrawTableRow(columns, line, element.AbsoluteX, top + ((offset + row) * RowHeightMm), size, pages[page]);
                running += PrintValueFormat.TryParseMoney(line.GetValueOrDefault(TotalKey), out var amount) ? amount : 0m;
            }

            if (slice.CarriedForward)
            {
                DrawCarry(columns, element, values.GetValueOrDefault(CarriedForwardKey, "Carried forward"), running, top + ((offset + slice.RowCount) * RowHeightMm), size, pages[page]);
            }
        }
    }

    private static void DrawCarry(List<(string Key, string Label, double Width)> columns, PrintLayoutElement element, string label, decimal amount, double y, double size, List<PrintPrimitive> page)
    {
        var x = element.AbsoluteX;
        foreach (var (key, _, width) in columns)
        {
            if (string.Equals(key, TotalKey, StringComparison.Ordinal))
            {
                page.Add(new PrintPrimitive(PrintPrimitiveKind.Text, element.AbsoluteX, y, Math.Max(1d, x - element.AbsoluteX - CellGapMm), RowHeightMm, label, size, Bold: true, Align: "right"));
                page.Add(new PrintPrimitive(PrintPrimitiveKind.Text, x, y, CellWidth(width, "right"), RowHeightMm, PrintValueFormat.Money(amount), size, Bold: true, Align: "right"));
                return;
            }

            x += width;
        }
    }

    private static void DrawTableHeader(List<(string Key, string Label, double Width)> columns, PrintLayoutElement element, double top, double size, List<PrintPrimitive> page)
    {
        var x = element.AbsoluteX;
        foreach (var (key, label, width) in columns)
        {
            var align = AlignOf(key);
            page.Add(new PrintPrimitive(PrintPrimitiveKind.Text, x, top, CellWidth(width, align), RowHeightMm, label, size, Bold: true, align));
            x += width;
        }

        page.Add(new PrintPrimitive(PrintPrimitiveKind.Line, element.AbsoluteX, top + RowHeightMm - 0.5d, x - element.AbsoluteX, 0d));
    }

    private static void DrawTableRow(List<(string Key, string Label, double Width)> columns, IReadOnlyDictionary<string, string> line, double left, double y, double size, List<PrintPrimitive> page)
    {
        var x = left;
        foreach (var (key, _, width) in columns)
        {
            var align = AlignOf(key);
            page.Add(new PrintPrimitive(PrintPrimitiveKind.Text, x, y, CellWidth(width, align), RowHeightMm, Fit(line.GetValueOrDefault(key, string.Empty), size, width), size, Align: align));
            x += width;
        }
    }

    private static string AlignOf(string key) => IsNumeric(key) ? "right" : "left";

    private static bool IsNumeric(string key) =>
        key.Contains("Quantity", StringComparison.Ordinal) || key.Contains("Price", StringComparison.Ordinal) || key.EndsWith("Total", StringComparison.Ordinal) || key.EndsWith("Rate", StringComparison.Ordinal);

    /// <summary>A right-aligned cell keeps a gap to the next column.</summary>
    /// <param name="width">The column width in mm.</param>
    /// <param name="align">The alignment of the cell.</param>
    /// <returns>The width of the cell text box.</returns>
    private static double CellWidth(double width, string align) => string.Equals(align, "right", StringComparison.Ordinal) ? Math.Max(1d, width - CellGapMm) : width;

    private static List<(string Key, string Label, double Width)> Columns(PrintLayoutElement element, IReadOnlyDictionary<string, string> values)
    {
        var definitions = PrintLayoutJson.Get(element.Raw, Table) is { } table && PrintLayoutJson.Get(table, "columns") is { } columns
            ? PrintLayoutJson.Items(columns).Where(column => column.ValueKind == System.Text.Json.JsonValueKind.Object).ToList()
            : [];
        if (definitions.Count == 0)
        {
            return [];
        }

        var fallback = element.Width > 0d ? element.Width / definitions.Count : 30d;
        return
        [
            .. definitions.Select(column =>
            {
                var key = PrintBindingText.Strip(PrintLayoutJson.GetText(column, "key"));
                var label = PrintLayoutJson.GetString(column, "label") is { } configured ? PrintBindingText.Replace(configured, path => values.GetValueOrDefault(path, string.Empty)) : key.Split('.')[^1];
                var width = PrintLayoutJson.GetNumber(column, "width") is > 0d and var declared ? declared : fallback;
                return (key, label, width);
            }),
        ];
    }

    private static void Draw(PrintLayoutElement element, IReadOnlyDictionary<string, string> values, PrintRenderData data, List<PrintPrimitive> page)
    {
        switch (element.Type)
        {
            case "divider":
                page.Add(new PrintPrimitive(PrintPrimitiveKind.Line, element.AbsoluteX, element.AbsoluteY, element.Width, 0d));
                break;
            case "image":
                DrawImage(element, data, page);
                break;
            case "swiss_qr_bill":
                if (data.QrBill is { } bill)
                {
                    page.AddRange(PrintQrBillPainter.Paint(element, bill));
                }
                else
                {
                    page.Add(new PrintPrimitive(PrintPrimitiveKind.Box, element.AbsoluteX, element.AbsoluteY, element.Width, element.Height));
                }

                break;
            case "signature_box":
                page.Add(new PrintPrimitive(PrintPrimitiveKind.Box, element.AbsoluteX, element.AbsoluteY, element.Width, element.Height));
                DrawText(element, Text(element, values), page);
                break;
            case "barcode":
            case "qr_code":
                DrawBarcode(element, values, page);
                break;
            case "container" or Table:
                break;
            default:
                DrawText(element, Text(element, values), page);
                break;
        }
    }

    private static void DrawImage(PrintLayoutElement element, PrintRenderData data, List<PrintPrimitive> page)
    {
        // An image bound to a picture of the letterhead is drawn when the company has uploaded it; an image without binding is a frame.
        if (PrintLayoutJson.GetString(element.Raw, "binding") is not { Length: > 0 } binding)
        {
            page.Add(new PrintPrimitive(PrintPrimitiveKind.Box, element.AbsoluteX, element.AbsoluteY, element.Width, element.Height));
            return;
        }

        var path = PrintBindingText.Strip(binding);
        if (data.Images.ContainsKey(path))
        {
            page.Add(new PrintPrimitive(PrintPrimitiveKind.Image, element.AbsoluteX, element.AbsoluteY, element.Width, element.Height, path));
        }
    }

    private static string Text(PrintLayoutElement element, IReadOnlyDictionary<string, string> values)
    {
        string Value(string path) => values.GetValueOrDefault(path, string.Empty);
        var binding = PrintLayoutJson.GetString(element.Raw, "binding");
        var content = PrintLayoutJson.GetText(element.Raw, "content");
        var text = binding is { Length: > 0 } && content.Length == 0
            ? Value(PrintBindingText.Strip(binding))
            : PrintBindingText.Replace(content, Value);
        return string.Equals(element.Type, "rich_text", StringComparison.Ordinal) ? PlainText(text) : text;
    }

    private static string PlainText(string html)
    {
        var withBreaks = LineBreaks.Replace(html, "\n");
        return WebUtility.HtmlDecode(Tags.Replace(withBreaks, string.Empty)).Trim();
    }

    private static double FontSize(PrintLayoutElement element) =>
        PrintLayoutJson.Get(element.Raw, "style") is { } style && PrintLayoutJson.GetNumber(style, "font_size_pt") is > 0d and var size ? size : DefaultFontPt;

    private static void DrawText(PrintLayoutElement element, string text, List<PrintPrimitive> page)
    {
        if (text.Length == 0)
        {
            return;
        }

        var style = PrintLayoutJson.Get(element.Raw, "style");
        var size = FontSize(element);
        var bold = style is { } s && (string.Equals(PrintLayoutJson.GetString(s, "font_weight"), "bold", StringComparison.OrdinalIgnoreCase) || string.Equals(PrintLayoutJson.GetText(s, "bold"), "1", StringComparison.Ordinal));
        var align = style is { } t && PrintLayoutJson.GetString(t, "text_align") is { Length: > 0 } configured ? configured : "left";
        var width = element.Width > 0d ? element.Width : 80d;
        var lineHeight = size * LineSpacing / PointsPerMm;
        var y = element.AbsoluteY;
        foreach (var line in Wrap(text, size, width))
        {
            if (element.Height > 0d && y + lineHeight > element.AbsoluteY + element.Height + 0.01d)
            {
                break;
            }

            page.Add(new PrintPrimitive(PrintPrimitiveKind.Text, element.AbsoluteX, y, width, lineHeight, line, size, bold, align));
            y += lineHeight;
        }
    }

    private static void DrawBarcode(PrintLayoutElement element, IReadOnlyDictionary<string, string> values, List<PrintPrimitive> page)
    {
        string Value(string path) => values.GetValueOrDefault(path, string.Empty);
        var isQr = string.Equals(element.Type, "qr_code", StringComparison.Ordinal);
        var barcode = PrintLayoutJson.Get(element.Raw, "barcode");
        var raw = isQr ? PrintLayoutJson.GetText(element.Raw, "content") : PrintLayoutJson.GetText(barcode ?? default, "value");
        var value = PrintBindingText.Replace(raw, Value).Trim();
        var symbology = isQr ? "qr" : PrintLayoutJson.GetString(barcode ?? default, "symbology") ?? "code128";
        if (value.Length > 0)
        {
            page.Add(new PrintPrimitive(PrintPrimitiveKind.Barcode, element.AbsoluteX, element.AbsoluteY, element.Width, element.Height, value, Symbology: symbology));
        }
    }

    private static string Fit(string text, double size, double widthMm)
    {
        var capacity = Math.Max(1, CharactersThatFit(size, widthMm));
        return text.Length <= capacity ? text : text[..capacity];
    }

    private static int CharactersThatFit(double size, double widthMm) => (int)Math.Floor(widthMm * PointsPerMm / (size * AverageGlyphWidth));

    private static List<string> Wrap(string text, double size, double widthMm)
    {
        var capacity = Math.Max(1, CharactersThatFit(size, widthMm));
        var lines = new List<string>();
        foreach (var paragraph in text.Replace("\r", string.Empty, StringComparison.Ordinal).Split('\n'))
        {
            var current = new StringBuilder();
            foreach (var word in paragraph.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                if (current.Length > 0 && current.Length + 1 + word.Length > capacity)
                {
                    lines.Add(current.ToString());
                    _ = current.Clear();
                }

                _ = current.Append(current.Length > 0 ? " " : string.Empty).Append(word);
                while (current.Length > capacity)
                {
                    lines.Add(current.ToString(0, capacity));
                    _ = current.Remove(0, capacity);
                }
            }

            lines.Add(current.ToString());
        }

        return lines;
    }
}
