// <copyright file="PrintLayoutWalker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Domain.PrintDesigner;

/// <summary>Reads the layout schema: flattens the tree of elements and adds the absolute position.</summary>
public static class PrintLayoutWalker
{
    /// <summary>Gets the element types the designer supports.</summary>
    public static IReadOnlyList<string> Types { get; } =
    [
        "text", "rich_text", "field", "table", "image", "barcode", "qr_code", "container", "divider", "page_number", "swiss_qr_bill", "signature_box", "legal_footer",
    ];

    /// <summary>Gets the top-level elements.</summary>
    /// <param name="layout">The layout schema.</param>
    /// <returns>The elements that are objects.</returns>
    public static IReadOnlyList<JsonElement> Elements(JsonElement layout) => PrintLayoutJson.Objects(PrintLayoutJson.Get(layout, "elements"));

    /// <summary>Gets every element of the tree with its page position.</summary>
    /// <param name="layout">The layout schema.</param>
    /// <returns>The elements, parents before their children.</returns>
    public static IReadOnlyList<PrintLayoutElement> Flatten(JsonElement layout)
    {
        var flat = new List<PrintLayoutElement>();
        Collect(Elements(layout), 0d, 0d, parent: null, flat);
        return flat;
    }

    /// <summary>Gets the elements of a type.</summary>
    /// <param name="layout">The layout schema.</param>
    /// <param name="type">The element type.</param>
    /// <returns>The elements.</returns>
    public static IReadOnlyList<PrintLayoutElement> OfType(JsonElement layout, string type) =>
        [.. Flatten(layout).Where(element => string.Equals(element.Type, type, StringComparison.Ordinal))];

    /// <summary>Gets every binding, binding path and table column path the layout reads.</summary>
    /// <param name="layout">The layout schema.</param>
    /// <returns>The distinct data paths, without braces.</returns>
    public static IReadOnlyList<string> BoundPaths(JsonElement layout)
    {
        var paths = new List<string>();
        foreach (var element in Flatten(layout))
        {
            paths.AddRange(PrintBindingText.Bindings(PrintLayoutJson.GetText(element.Raw, "content")));
            if (PrintLayoutJson.Get(element.Raw, "barcode") is { } barcode)
            {
                paths.AddRange(PrintBindingText.Bindings(PrintLayoutJson.GetText(barcode, "value")));
            }

            if (PrintLayoutJson.GetString(element.Raw, "binding") is { Length: > 0 } binding)
            {
                paths.Add(PrintBindingText.Strip(binding));
            }

            if (PrintLayoutJson.Get(element.Raw, "table") is { } table && PrintLayoutJson.Get(table, "columns") is { ValueKind: JsonValueKind.Array } columns)
            {
                paths.AddRange(PrintLayoutJson.Items(columns)
                    .Select(column => PrintLayoutJson.GetString(column, "key"))
                    .OfType<string>()
                    .Select(PrintBindingText.Strip));
            }
        }

        return [.. paths.Distinct(StringComparer.Ordinal)];
    }

    private static void Collect(IReadOnlyList<JsonElement> elements, double offsetX, double offsetY, string? parent, List<PrintLayoutElement> flat)
    {
        foreach (var element in elements)
        {
            var absoluteX = offsetX + (PrintLayoutJson.GetNumber(element, "x") ?? 0d);
            var absoluteY = offsetY + (PrintLayoutJson.GetNumber(element, "y") ?? 0d);
            var node = new PrintLayoutElement(element, absoluteX, absoluteY, parent);
            flat.Add(node);
            var children = PrintLayoutJson.Objects(PrintLayoutJson.Get(element, "children"));
            if (children.Count > 0)
            {
                Collect(children, absoluteX, absoluteY, PrintLayoutJson.GetString(element, "id"), flat);
            }
        }
    }
}
