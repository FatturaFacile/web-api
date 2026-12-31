// <copyright file="PrintTemplateJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.PrintDesigner;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Reads and writes the JSON columns of the print designer.</summary>
public static class PrintTemplateJson
{
    /// <summary>The layout of a template without elements.</summary>
    public const string EmptyLayout = /*lang=json,strict*/ "{\"elements\":[]}";

    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web) { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <summary>Reads a stored JSON text as a detached element.</summary>
    /// <param name="json">The text.</param>
    /// <returns>The element; an empty layout when the text is missing or malformed.</returns>
    public static JsonElement Read(string? json) => ReadOrDefault(json, EmptyLayout);

    /// <summary>Reads a stored JSON text that may be missing.</summary>
    /// <param name="json">The text.</param>
    /// <returns>The element, or <see langword="null"/> when the text is missing or malformed.</returns>
    public static JsonElement? ReadOptional(string? json) => string.IsNullOrWhiteSpace(json) ? null : TryParse(json);

    /// <summary>Gets the JSON stored for the protected zones of a version.</summary>
    /// <param name="zones">The zones.</param>
    /// <returns>The JSON list.</returns>
    public static string WriteZones(IEnumerable<ProtectedRegulatoryZone> zones)
    {
        ArgumentNullException.ThrowIfNull(zones);
        return JsonSerializer.Serialize(
            zones.Select(zone => new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["zone_type"] = zone.ZoneType,
                ["enforced_font_family"] = zone.EnforcedFontFamily,
                ["perforation_scissors_line_enabled"] = zone.PerforationScissorsLineEnabled,
                ["is_locked"] = zone.IsLocked,
            }),
            Options);
    }

    /// <summary>Gets the JSON stored for the sheet of a version.</summary>
    /// <param name="template">The template.</param>
    /// <returns>The JSON object.</returns>
    public static string WriteGeometry(PrintDocumentTemplate template)
    {
        ArgumentNullException.ThrowIfNull(template);
        return JsonSerializer.Serialize(
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["document_type"] = template.DocumentType,
                ["page_size"] = template.PageSize,
                ["orientation"] = template.Orientation,
                ["custom_width_mm"] = template.CustomWidthMm,
                ["custom_height_mm"] = template.CustomHeightMm,
            },
            Options);
    }

    private static JsonElement ReadOrDefault(string? json, string fallback) => (string.IsNullOrWhiteSpace(json) ? null : TryParse(json)) ?? Parse(fallback);

    private static JsonElement? TryParse(string json)
    {
        try
        {
            return Parse(json);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static JsonElement Parse(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }
}
