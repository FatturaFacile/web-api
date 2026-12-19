// <copyright file="PrintLayoutSchemaValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace FatturaFacile.Domain.PrintDesigner;

/// <summary>
/// Structural validation of a layout schema: element types and ids, millimetre geometry inside the sheet, closed vocabularies, every
/// {{binding}} and every conditional expression checked against the whitelist of data paths (no code can reach the render engine), and a safe
/// print stylesheet.
/// </summary>
public sealed partial class PrintLayoutSchemaValidator
{
    /// <summary>The most elements a layout may have.</summary>
    public const int MaxElements = 400;

    /// <summary>The deepest nesting of containers.</summary>
    public const int MaxDepth = 5;

    /// <summary>The longest print stylesheet.</summary>
    public const int MaxCssLength = 20000;

    private const double Tolerance = 0.01;

    private static readonly string[] Regions = ["header", "body", "footer"];
    private static readonly string[] Repeats = ["first", "all", "last"];
    private static readonly string[] Flows = ["fixed", "after_table"];
    private static readonly string[] Alignments = ["left", "center", "right", "justify"];
    private static readonly string[] Symbologies = ["code128", "ean13", "qr"];

    private readonly PrintExpressionParser _parser = new();

    /// <summary>Gets the fonts a template may use (the Swiss payment part narrows them to the SIX list).</summary>
    public static IReadOnlyList<string> Fonts { get; } = ["Liberation Sans", "Arial", "Helvetica", "DejaVu Sans", "Times New Roman", "Courier New"];

    [GeneratedRegex("^#[0-9A-Fa-f]{3,8}$", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex ColorPattern { get; }

    [GeneratedRegex(@"@import|expression\s*\(|javascript:|behavior\s*:|-moz-binding|<\s*/?\s*(?:script|style|iframe|link)|url\s*\(\s*['""]?\s*(?:https?:|//|file:|data:text)", RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex ForbiddenCss { get; }

    /// <summary>Validates a layout.</summary>
    /// <param name="layout">The layout schema.</param>
    /// <param name="page">The sheet.</param>
    /// <param name="allowedPaths">The standard paths plus the custom calculated fields of the company.</param>
    /// <param name="css">The print stylesheet, if any.</param>
    /// <returns>The violations.</returns>
    public IReadOnlyList<PrintLayoutViolation> Validate(JsonElement layout, PrintPageGeometry page, IReadOnlySet<string> allowedPaths, string? css = null)
    {
        ArgumentNullException.ThrowIfNull(page);
        ArgumentNullException.ThrowIfNull(allowedPaths);
        if (PrintLayoutJson.Get(layout, "elements") is not { ValueKind: JsonValueKind.Array })
        {
            return [PrintLayoutViolation.Error("layout_elements_missing")];
        }

        var violations = new List<PrintLayoutViolation>();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var count = CheckLevel(PrintLayoutWalker.Elements(layout), page.Width, page.Height, 1, allowedPaths, seen, violations);
        if (count > MaxElements)
        {
            violations.Add(PrintLayoutViolation.Error("too_many_elements", ("max", MaxElements)));
        }

        if (css is not null)
        {
            violations.AddRange(CheckCss(css));
        }

        return violations;
    }

    /// <summary>Validates an expression against the whitelist.</summary>
    /// <param name="expression">The expression.</param>
    /// <param name="allowedPaths">The data paths the expression may read.</param>
    /// <param name="elementId">The element that carries the expression.</param>
    /// <returns>The violation, or <see langword="null"/> when the expression is valid.</returns>
    public PrintLayoutViolation? CheckExpression(string expression, IReadOnlySet<string> allowedPaths, string? elementId = null)
    {
        ArgumentNullException.ThrowIfNull(expression);
        ArgumentNullException.ThrowIfNull(allowedPaths);
        IReadOnlyList<string> paths;
        try
        {
            paths = _parser.Paths(expression);
        }
        catch (PrintExpressionException exception)
        {
            return PrintLayoutViolation.ErrorOn("expression_invalid", elementId ?? string.Empty, ("expression", expression), ("reason", exception.Message));
        }

        var unknown = paths.FirstOrDefault(path => !allowedPaths.Contains(path));
        return unknown is null ? null : PrintLayoutViolation.ErrorOn("expression_path_not_allowed", elementId ?? string.Empty, ("expression", expression), ("path", unknown));
    }

    private static bool IsOneOf(JsonElement? value, string[] allowed) =>
        value is { ValueKind: JsonValueKind.String } text && allowed.Contains(text.GetString(), StringComparer.Ordinal);

    private static void CheckGeometry(JsonElement element, string id, double boundWidth, double boundHeight, int depth, List<PrintLayoutViolation> violations)
    {
        var values = new double[4];
        var keys = new[] { "x", "y", "width", "height" };
        for (var index = 0; index < keys.Length; index++)
        {
            if (PrintLayoutJson.GetNumber(element, keys[index]) is not { } number || number < 0d)
            {
                violations.Add(PrintLayoutViolation.ErrorOn("element_geometry_invalid", id, ("field", keys[index])));
                return;
            }

            values[index] = number;
        }

        var (x, y, width, height) = (values[0], values[1], values[2], values[3]);
        if (width + height <= 0d)
        {
            violations.Add(PrintLayoutViolation.ErrorOn("element_geometry_invalid", id, ("field", "size")));
            return;
        }

        if (x + width > boundWidth + Tolerance || y + height > boundHeight + Tolerance)
        {
            var code = depth > 1 ? "element_outside_container" : "element_outside_page";
            violations.Add(PrintLayoutViolation.ErrorOn(code, id, ("id", id)).At(x, y, width, height, boundHeight));
        }
    }

    private static void CheckVocabulary(JsonElement element, string id, List<PrintLayoutViolation> violations)
    {
        foreach (var (key, values) in new (string, string[])[] { ("region", Regions), ("repeat", Repeats), ("flow", Flows) })
        {
            var value = PrintLayoutJson.Get(element, key);
            if (value is not null && !IsOneOf(value, values))
            {
                violations.Add(PrintLayoutViolation.ErrorOn("element_property_invalid", id, ("property", key)));
            }
        }

        if (string.Equals(PrintLayoutJson.GetText(element, "type"), "barcode", StringComparison.Ordinal)
            && PrintLayoutJson.Get(element, "barcode") is { } barcode
            && PrintLayoutJson.Get(barcode, "symbology") is { } symbology
            && !IsOneOf(symbology, Symbologies))
        {
            violations.Add(PrintLayoutViolation.ErrorOn("barcode_symbology_invalid", id, ("symbology", PrintLayoutJson.Text(symbology))));
        }
    }

    private static void CheckStyle(JsonElement element, string id, List<PrintLayoutViolation> violations)
    {
        var style = PrintLayoutJson.Get(element, "style");
        if (style is null)
        {
            return;
        }

        if (style.Value.ValueKind is not (JsonValueKind.Object or JsonValueKind.Array))
        {
            violations.Add(PrintLayoutViolation.ErrorOn("element_property_invalid", id, ("property", "style")));
            return;
        }

        var css = style.Value;
        if (PrintLayoutJson.Get(css, "font_family") is { } font && !IsOneOf(font, [.. Fonts]))
        {
            violations.Add(PrintLayoutViolation.ErrorOn("font_not_available", id, ("font", PrintLayoutJson.Text(font))));
        }

        if (PrintLayoutJson.Get(css, "font_size_pt") is { } size && PrintLayoutJson.Number(size) is not (>= 4d and <= 96d))
        {
            violations.Add(PrintLayoutViolation.ErrorOn("font_size_invalid", id, ("size", PrintLayoutJson.Text(size))));
        }

        if (PrintLayoutJson.Get(css, "text_align") is { } align && !IsOneOf(align, Alignments))
        {
            violations.Add(PrintLayoutViolation.ErrorOn("element_property_invalid", id, ("property", "text_align")));
        }

        foreach (var key in new[] { "color", "background", "border_color" })
        {
            if (PrintLayoutJson.Get(css, key) is { } color && !(color.ValueKind == JsonValueKind.String && ColorPattern.IsMatch(color.GetString()!)))
            {
                violations.Add(PrintLayoutViolation.ErrorOn("color_invalid", id, ("property", key)));
            }
        }
    }

    private static List<PrintLayoutViolation> CheckCss(string css)
    {
        var violations = new List<PrintLayoutViolation>();
        if (css.Length > MaxCssLength)
        {
            violations.Add(PrintLayoutViolation.Error("css_too_long", ("max", MaxCssLength)));
        }
        else if (ForbiddenCss.IsMatch(css))
        {
            violations.Add(PrintLayoutViolation.Error("css_not_allowed"));
        }

        return violations;
    }

    private static void CheckTable(JsonElement element, string id, IReadOnlySet<string> allowed, List<PrintLayoutViolation> violations)
    {
        var table = PrintLayoutJson.Get(element, "table");
        if (table is null || PrintLayoutJson.Get(table.Value, "columns") is not { ValueKind: JsonValueKind.Array } columns || columns.GetArrayLength() == 0)
        {
            violations.Add(PrintLayoutViolation.ErrorOn("table_columns_missing", id));
            return;
        }

        var total = 0d;
        foreach (var column in PrintLayoutJson.Items(columns))
        {
            var key = PrintLayoutJson.GetString(column, "key") is { } raw ? PrintBindingText.Strip(raw) : string.Empty;
            if (key.Length == 0 || !allowed.Contains(key))
            {
                violations.Add(PrintLayoutViolation.ErrorOn("binding_not_allowed", id, ("path", key)));
            }

            total += PrintLayoutJson.GetNumber(column, "width") ?? 0d;
        }

        var width = PrintLayoutJson.GetNumber(element, "width") ?? 0d;
        if (total > width + 0.5d)
        {
            violations.Add(PrintLayoutViolation.ErrorOn("table_columns_too_wide", id, ("columns", Math.Round(total, 2, MidpointRounding.AwayFromZero)), ("width", width)));
        }
    }

    private int CheckLevel(IReadOnlyList<JsonElement> elements, double boundWidth, double boundHeight, int depth, IReadOnlySet<string> allowed, HashSet<string> seen, List<PrintLayoutViolation> violations)
    {
        var count = 0;
        foreach (var element in elements)
        {
            count++;
            var id = PrintLayoutJson.GetString(element, "id") ?? string.Empty;
            var type = PrintLayoutJson.GetText(element, "type");
            if (id.Length == 0 || Encoding.UTF8.GetByteCount(id) > 64)
            {
                violations.Add(PrintLayoutViolation.Error("element_id_invalid"));
            }
            else if (seen.Contains(id))
            {
                violations.Add(PrintLayoutViolation.ErrorOn("element_id_duplicate", id, ("id", id)));
            }

            _ = seen.Add(id);
            if (!PrintLayoutWalker.Types.Contains(type, StringComparer.Ordinal))
            {
                violations.Add(PrintLayoutViolation.ErrorOn("element_type_invalid", id, ("type", type)));
                continue;
            }

            CheckGeometry(element, id, boundWidth, boundHeight, depth, violations);
            CheckVocabulary(element, id, violations);
            CheckStyle(element, id, violations);
            CheckBindings(element, id, allowed, violations);
            if (string.Equals(type, "table", StringComparison.Ordinal))
            {
                CheckTable(element, id, allowed, violations);
            }

            if (PrintLayoutJson.Get(element, "children") is { } list && PrintLayoutJson.Items(list).Count > 0)
            {
                count += CheckChildren(element, id, depth, allowed, seen, violations);
            }
        }

        return count;
    }

    private int CheckChildren(JsonElement element, string id, int depth, IReadOnlySet<string> allowed, HashSet<string> seen, List<PrintLayoutViolation> violations)
    {
        var children = PrintLayoutJson.Objects(PrintLayoutJson.Get(element, "children"));
        if (!string.Equals(PrintLayoutJson.GetText(element, "type"), "container", StringComparison.Ordinal))
        {
            violations.Add(PrintLayoutViolation.ErrorOn("children_only_in_container", id));
            return 0;
        }

        if (depth >= MaxDepth)
        {
            violations.Add(PrintLayoutViolation.ErrorOn("container_too_deep", id, ("max", MaxDepth)));
            return 0;
        }

        return CheckLevel(children, PrintLayoutJson.GetNumber(element, "width") ?? 0d, PrintLayoutJson.GetNumber(element, "height") ?? 0d, depth + 1, allowed, seen, violations);
    }

    private void CheckBindings(JsonElement element, string id, IReadOnlySet<string> allowed, List<PrintLayoutViolation> violations)
    {
        var paths = new List<string>();
        paths.AddRange(PrintBindingText.Bindings(PrintLayoutJson.GetText(element, "content")));
        if (PrintLayoutJson.Get(element, "barcode") is { } barcode)
        {
            paths.AddRange(PrintBindingText.Bindings(PrintLayoutJson.GetText(barcode, "value")));
        }

        if (PrintLayoutJson.GetString(element, "binding") is { Length: > 0 } binding)
        {
            paths.Add(PrintBindingText.Strip(binding));
        }

        violations.AddRange(paths.Where(path => !allowed.Contains(path)).Select(path => PrintLayoutViolation.ErrorOn("binding_not_allowed", id, ("path", path))));
        if (PrintLayoutJson.GetString(element, "visible_if") is { } condition && !string.IsNullOrWhiteSpace(condition)
            && CheckExpression(condition, allowed, id) is { } violation)
        {
            violations.Add(violation);
        }
    }
}
