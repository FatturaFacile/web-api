// <copyright file="PrintLabelsPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Inventory.Labels;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Api.Inventory;

/// <summary>
/// The fields of a label print request body, read with partial-update semantics (absent, null or value).
/// </summary>
public sealed class PrintLabelsPayload
{
    private readonly JsonFieldReader _reader;
    private readonly PrintLabelsCommand _template;

    private PrintLabelsPayload(JsonFieldReader reader, PrintLabelsCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="inline">Whether the PDF is displayed in the browser instead of downloaded.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static PrintLabelsPayload Parse(JsonElement body, bool inline)
    {
        var reader = new JsonFieldReader();
        var command = new PrintLabelsCommand
        {
            LayoutMode = reader.ReadString(body, "layout_mode"),
            Preset = reader.ReadString(body, "preset"),
            Layout = ReadLayout(reader, body),
            StartOffset = reader.ReadInt(body, "start_offset"),
            Items = reader.ReadArray(body, "items").Select((item, index) => ReadItem(reader, item, index)),
            ContentOptions = ReadContentOptions(reader, body),
            Inline = inline,
        };
        return new PrintLabelsPayload(reader, command);
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<PrintLabelsCommand> EnsureTypesAsync(IValidator<PrintLabelsCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_template, validator, cancellationToken);

    private static LabelItemInput ReadItem(JsonFieldReader reader, JsonElement item, int index)
    {
        var key = "items." + index.ToString(CultureInfo.InvariantCulture);
        return new LabelItemInput(
            reader.ReadGuid(item, "product_id", key + ".product_id").Value,
            reader.ReadInt(item, "quantity", key + ".quantity").Value);
    }

    private static Optional<LabelLayoutInput?> ReadLayout(JsonFieldReader reader, JsonElement body)
    {
        var layout = reader.ReadStructure(body, "layout");
        return layout.HasValue ? LayoutOf(reader, layout.Value) : default;
    }

    private static Optional<LabelLayoutInput?> LayoutOf(JsonFieldReader reader, JsonElement? value) =>
        value is { ValueKind: JsonValueKind.Object } geometry
            ? new Optional<LabelLayoutInput?>(new LabelLayoutInput(
                reader.ReadDecimal(geometry, "page_width_mm", "layout.page_width_mm").Value,
                reader.ReadDecimal(geometry, "page_height_mm", "layout.page_height_mm").Value,
                reader.ReadDecimal(geometry, "margin_top_mm", "layout.margin_top_mm").Value,
                reader.ReadDecimal(geometry, "margin_right_mm", "layout.margin_right_mm").Value,
                reader.ReadDecimal(geometry, "margin_bottom_mm", "layout.margin_bottom_mm").Value,
                reader.ReadDecimal(geometry, "margin_left_mm", "layout.margin_left_mm").Value,
                reader.ReadInt(geometry, "rows", "layout.rows").Value,
                reader.ReadInt(geometry, "cols", "layout.cols").Value,
                reader.ReadDecimal(geometry, "label_width_mm", "layout.label_width_mm").Value,
                reader.ReadDecimal(geometry, "label_height_mm", "layout.label_height_mm").Value,
                reader.ReadDecimal(geometry, "gap_x_mm", "layout.gap_x_mm").Value,
                reader.ReadDecimal(geometry, "gap_y_mm", "layout.gap_y_mm").Value))
            : new Optional<LabelLayoutInput?>(value: null);

    private static Optional<LabelContentOptionsInput?> ReadContentOptions(JsonFieldReader reader, JsonElement body)
    {
        var options = reader.ReadStructure(body, "content_options");
        return options.HasValue ? OptionsOf(reader, options.Value) : default;
    }

    private static Optional<LabelContentOptionsInput?> OptionsOf(JsonFieldReader reader, JsonElement? value) =>
        value is { ValueKind: JsonValueKind.Object } section
            ? new Optional<LabelContentOptionsInput?>(new LabelContentOptionsInput(
                reader.ReadBoolean(section, "show_name", "content_options.show_name").Value,
                reader.ReadBoolean(section, "show_sku", "content_options.show_sku").Value,
                reader.ReadBoolean(section, "show_price", "content_options.show_price").Value,
                reader.ReadBoolean(section, "price_includes_tax", "content_options.price_includes_tax").Value,
                reader.ReadBoolean(section, "show_barcode", "content_options.show_barcode").Value,
                reader.ReadString(section, "barcode_type", "content_options.barcode_type").Value,
                reader.ReadDecimal(section, "font_size_pt", "content_options.font_size_pt").Value))
            : new Optional<LabelContentOptionsInput?>(value: null);
}
