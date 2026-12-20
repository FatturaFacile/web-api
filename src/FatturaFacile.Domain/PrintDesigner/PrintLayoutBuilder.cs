// <copyright file="PrintLayoutBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;

namespace FatturaFacile.Domain.PrintDesigner;

/// <summary>
/// Builds the JSON elements of a layout schema (millimetres from the top left corner of the sheet). The system templates are written with it, so
/// that the geometry and the vocabulary stay in one place and every template passes the same schema validation as a layout saved by a company.
/// </summary>
public static class PrintLayoutBuilder
{
    private const string FontFamily = "Liberation Sans";

    /// <summary>Builds a layout from its elements.</summary>
    /// <param name="elements">The top-level elements.</param>
    /// <returns>The JSON text of the layout schema.</returns>
    public static string Layout(params JsonObject[] elements)
    {
        ArgumentNullException.ThrowIfNull(elements);
        var list = new JsonArray();
        foreach (var element in elements)
        {
            list.Add(element);
        }

        return new JsonObject { ["elements"] = list }.ToJsonString();
    }

    /// <summary>Builds a text element; the content may carry {{bindings}} and line breaks.</summary>
    /// <param name="id">The element id.</param>
    /// <param name="area">The position and size.</param>
    /// <param name="content">The content.</param>
    /// <param name="size">The font size in points.</param>
    /// <param name="bold">Whether the text is bold.</param>
    /// <param name="align">The alignment: left, center, right or justify.</param>
    /// <returns>The element.</returns>
    public static JsonObject Text(string id, PrintArea area, string content, double size, bool bold = false, string align = "left") =>
        Frame("text", id, area).Put("content", content).Styled(size, bold, align);

    /// <summary>Builds a rich text element.</summary>
    /// <param name="id">The element id.</param>
    /// <param name="area">The position and size.</param>
    /// <param name="content">The content.</param>
    /// <param name="size">The font size in points.</param>
    /// <param name="align">The alignment.</param>
    /// <returns>The element.</returns>
    public static JsonObject RichText(string id, PrintArea area, string content, double size, string align = "left") =>
        Frame("rich_text", id, area).Put("content", content).Styled(size, bold: false, align);

    /// <summary>Builds an image element bound to a picture of the letterhead.</summary>
    /// <param name="id">The element id.</param>
    /// <param name="area">The position and size.</param>
    /// <param name="binding">The image path, for example Brand.Logo.</param>
    /// <returns>The element.</returns>
    public static JsonObject Image(string id, PrintArea area, string binding) =>
        Frame("image", id, area).Put("binding", "{{" + binding + "}}");

    /// <summary>Builds a horizontal rule.</summary>
    /// <param name="id">The element id.</param>
    /// <param name="x">The left edge.</param>
    /// <param name="y">The vertical position.</param>
    /// <param name="width">The length.</param>
    /// <returns>The element.</returns>
    public static JsonObject Divider(string id, double x, double y, double width) => Frame("divider", id, new PrintArea(x, y, width, 0d));

    /// <summary>Builds the table of the document lines.</summary>
    /// <param name="id">The element id.</param>
    /// <param name="area">The position and size (the height is nominal).</param>
    /// <param name="size">The font size in points.</param>
    /// <param name="reserveBottomMm">The space kept free at the bottom of every page the table uses, for blocks drawn at a fixed position after it (zero when the blocks use <see cref="AfterTable"/>).</param>
    /// <param name="columns">The columns: the line field, the caption (it may carry a {{Caption.*}} binding) and the width.</param>
    /// <returns>The element.</returns>
    public static JsonObject Table(string id, PrintArea area, double size, double reserveBottomMm, params (string Key, string Label, double Width)[] columns)
    {
        ArgumentNullException.ThrowIfNull(columns);
        var list = new JsonArray();
        foreach (var (key, label, columnWidth) in columns)
        {
            list.Add(new JsonObject { ["key"] = "{{" + key + "}}", ["label"] = label, ["width"] = columnWidth });
        }

        var table = new JsonObject { ["columns"] = list };
        if (reserveBottomMm > 0d)
        {
            table["reserve_bottom_mm"] = reserveBottomMm;
        }

        return Frame("table", id, area).Put("table", table).Styled(size, bold: false, "left");
    }

    /// <summary>Builds a linear barcode.</summary>
    /// <param name="id">The element id.</param>
    /// <param name="area">The position and size.</param>
    /// <param name="symbology">The symbology: code128, ean13 or qr.</param>
    /// <param name="value">The value, with {{bindings}}.</param>
    /// <returns>The element.</returns>
    public static JsonObject Barcode(string id, PrintArea area, string symbology, string value) =>
        Frame("barcode", id, area).Put("barcode", new JsonObject { ["symbology"] = symbology, ["value"] = value });

    /// <summary>Builds a QR code.</summary>
    /// <param name="id">The element id.</param>
    /// <param name="x">The left edge.</param>
    /// <param name="y">The top edge.</param>
    /// <param name="size">The side of the square.</param>
    /// <param name="content">The content, with {{bindings}}.</param>
    /// <returns>The element.</returns>
    public static JsonObject QrCode(string id, double x, double y, double size, string content) =>
        Frame("qr_code", id, new PrintArea(x, y, size, size)).Put("content", content);

    /// <summary>Builds a signature box.</summary>
    /// <param name="id">The element id.</param>
    /// <param name="area">The position and size.</param>
    /// <param name="role">The signer: carrier, driver or recipient.</param>
    /// <param name="caption">The caption printed in the box, with {{bindings}}.</param>
    /// <returns>The element.</returns>
    public static JsonObject Signature(string id, PrintArea area, string role, string caption) =>
        Frame("signature_box", id, area).Put("role", role).Put("content", caption).Styled(8d, bold: false, "left");

    /// <summary>Builds the page counter ("1 / 2"), drawn on every page.</summary>
    /// <param name="id">The element id.</param>
    /// <param name="x">The left edge.</param>
    /// <param name="y">The top edge.</param>
    /// <param name="width">The width.</param>
    /// <returns>The element.</returns>
    public static JsonObject PageNumber(string id, double x, double y, double width) =>
        Frame("page_number", id, new PrintArea(x, y, width, 5d)).Put("content", "{{Page.Number}} / {{Page.Total}}").Styled(8d, bold: false, "right");

    /// <summary>Builds the legal footer: a text drawn in the footer region of every page.</summary>
    /// <param name="id">The element id.</param>
    /// <param name="area">The position and size.</param>
    /// <param name="content">The content, with {{bindings}}.</param>
    /// <param name="size">The font size in points.</param>
    /// <returns>The element.</returns>
    public static JsonObject LegalFooter(string id, PrintArea area, string content, double size) =>
        Frame("legal_footer", id, area).Put("content", content).Put("region", "footer").Put("repeat", "all").Styled(size, bold: false, "left");

    /// <summary>Builds the Swiss QR-bill payment part: 210 x 105 mm at the bottom of the last page.</summary>
    /// <param name="id">The element id.</param>
    /// <param name="y">The top edge (the sheet height minus 105 mm).</param>
    /// <returns>The element.</returns>
    public static JsonObject SwissQrBill(string id, double y)
    {
        var config = new JsonObject
        {
            ["receipt"] = new JsonObject { ["width"] = 62, ["height"] = 105 },
            ["payment"] = new JsonObject { ["width"] = 148, ["height"] = 105 },
            ["qr"] = new JsonObject { ["size"] = 46, ["cross"] = 7 },
            ["fields"] = new JsonArray("account", "reference", "additional_information", "payable_by", "currency", "amount"),
            ["reference_type"] = "QRR",
            ["perforation_scissors_line"] = true,
            ["font_family"] = FontFamily,
            ["title_pt"] = 11,
            ["receipt_heading_pt"] = 6,
            ["receipt_value_pt"] = 8,
            ["payment_heading_pt"] = 8,
            ["payment_value_pt"] = 10,
        };
        return Frame("swiss_qr_bill", id, new PrintArea(0d, y, PrintZoneTypes.QrBillWidthMm, PrintZoneTypes.QrBillHeightMm)).Put("qr_bill", config).OnLastPage();
    }

    /// <summary>Shows an element only when an expression is true.</summary>
    /// <param name="element">The element.</param>
    /// <param name="expression">The expression, for example Document.Currency == 'EUR'.</param>
    /// <returns>The same element.</returns>
    public static JsonObject VisibleIf(this JsonObject element, string expression)
    {
        ArgumentNullException.ThrowIfNull(element);
        return element.Put("visible_if", expression);
    }

    /// <summary>Draws an element on the last page of the document only (totals, notices, payment part).</summary>
    /// <param name="element">The element.</param>
    /// <returns>The same element.</returns>
    public static JsonObject OnLastPage(this JsonObject element)
    {
        ArgumentNullException.ThrowIfNull(element);
        return element.Put("repeat", "last");
    }

    /// <summary>
    /// Places an element under the last row of the table (flow "after_table"): it keeps its layout relative to the other elements that flow, follows the
    /// table to the page where the table ends and moves to a new page when it does not fit. It replaces "repeat: last" plus a reserved bottom space.
    /// </summary>
    /// <param name="element">The element.</param>
    /// <returns>The same element.</returns>
    public static JsonObject AfterTable(this JsonObject element)
    {
        ArgumentNullException.ThrowIfNull(element);
        return element.Put("flow", "after_table");
    }

    /// <summary>Makes the text of an element bold.</summary>
    /// <param name="element">The element.</param>
    /// <returns>The same element.</returns>
    public static JsonObject Bold(this JsonObject element)
    {
        ArgumentNullException.ThrowIfNull(element);
        if (element["style"] is JsonObject style)
        {
            style["font_weight"] = "bold";
        }

        return element;
    }

    private static JsonObject Frame(string type, string id, PrintArea area) => new()
    {
        ["id"] = id,
        ["type"] = type,
        ["x"] = Round(area.X),
        ["y"] = Round(area.Y),
        ["width"] = Round(area.Width),
        ["height"] = Round(area.Height),
    };

    private static JsonObject Put(this JsonObject element, string name, JsonNode value)
    {
        element[name] = value;
        return element;
    }

    private static JsonObject Put(this JsonObject element, string name, string value)
    {
        element[name] = value;
        return element;
    }

    private static JsonObject Styled(this JsonObject element, double size, bool bold, string align)
    {
        var style = new JsonObject { ["font_family"] = FontFamily, ["font_size_pt"] = size, ["text_align"] = align };
        if (bold)
        {
            style["font_weight"] = "bold";
        }

        element["style"] = style;
        return element;
    }

    private static double Round(double value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
