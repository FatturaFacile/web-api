// <copyright file="PrintTemplateLayout.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.CustomFields;

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>What the renderer needs of a template, saved or not.</summary>
/// <param name="PageFormat">The sheet.</param>
/// <param name="Orientation">The orientation.</param>
/// <param name="Margins">The margins object.</param>
/// <param name="Fonts">The fonts object.</param>
/// <param name="Palette">The colours object.</param>
/// <param name="Blocks">The blocks array.</param>
/// <param name="CustomCss">The style sheet.</param>
public sealed record PrintTemplateLayout(
    string PageFormat,
    string Orientation,
    JsonElement Margins,
    JsonElement Fonts,
    JsonElement Palette,
    JsonElement Blocks,
    string? CustomCss)
{
    /// <summary>Reads the layout of a stored template.</summary>
    /// <param name="template">The template.</param>
    /// <returns>The layout.</returns>
    public static PrintTemplateLayout Of(CustomPrintTemplate template)
    {
        ArgumentNullException.ThrowIfNull(template);
        return new(
            template.PageFormat,
            template.Orientation,
            CustomFieldJson.ParseObject(template.MarginsJson),
            CustomFieldJson.ParseObject(template.FontsJson),
            CustomFieldJson.ParseObject(template.PaletteJson),
            CustomFieldJson.Parse(template.BlocksJson) ?? CustomFieldJson.ParseObject(json: null),
            template.CustomCss);
    }

    /// <summary>Reads the layout of an unsaved template of the designer.</summary>
    /// <param name="input">The template.</param>
    /// <returns>The layout.</returns>
    public static PrintTemplateLayout Of(PrintTemplateInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        var empty = CustomFieldJson.ParseObject(json: null);
        return new(
            input.PageFormat.Value ?? "A4",
            input.Orientation.Value ?? "portrait",
            input.Margins.Value ?? empty,
            input.Fonts.Value ?? empty,
            input.Palette.Value ?? empty,
            input.Blocks.Value ?? empty,
            input.CustomCss.Value);
    }
}
