// <copyright file="PrintTemplatePortability.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.CustomFields;

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>The export envelope of a template and the custom fields it shows.</summary>
public static partial class PrintTemplatePortability
{
    /// <summary>The format marker of the envelope.</summary>
    public const string Format = "fatturafacile.print-template";

    /// <summary>The newest schema version.</summary>
    public const int SchemaVersion = 1;

    [GeneratedRegex(@"\{\{[^}]{0,200}?\bcustom\.(?<key>[a-z][a-z0-9_]{0,62})", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex DocumentFieldPattern { get; }

    [GeneratedRegex(@"\{\{[^}]{0,200}?customer\.custom_fields(?:_display)?\.(?<key>[a-z][a-z0-9_]{0,62})", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex CustomerFieldPattern { get; }

    /// <summary>Reads the template of an envelope; unknown fields are ignored.</summary>
    /// <param name="template">The template object.</param>
    /// <returns>The fields.</returns>
    public static PrintTemplateInput Input(JsonElement template)
    {
        Optional<string?> Text(string name)
        {
            if (!template.TryGetProperty(name, out var value))
            {
                return default;
            }

            var text = value.ValueKind == JsonValueKind.String ? value.GetString()!.Trim() : null;
            return new(string.IsNullOrEmpty(text) ? null : text);
        }

        Optional<JsonElement?> Structure(string name) =>
            PrintJson.Get(template, name) is { } value ? new(value.Clone()) : default;

        return new PrintTemplateInput
        {
            DocumentType = Text("document_type"),
            Code = Text("code"),
            Name = Text("name"),
            Description = Text("description"),
            Language = Text("language"),
            Brand = Text("brand"),
            ProductLine = Text("product_line"),
            PageFormat = Text("page_format").Value is { } format ? new(format) : default,
            Orientation = Text("orientation").Value is { } orientation ? new(orientation) : default,
            Margins = Structure("margins"),
            Fonts = Structure("fonts"),
            Palette = Structure("palette"),
            Blocks = Structure("blocks"),
            CustomCss = Text("custom_css"),
        };
    }

    /// <summary>Finds the custom fields the blocks show.</summary>
    /// <param name="blocks">The blocks.</param>
    /// <param name="documentType">The document type.</param>
    /// <returns>The entity and key of each, once.</returns>
    public static IReadOnlyList<(string Entity, string Key)> Fields(JsonElement blocks, string documentType)
    {
        var fields = new List<(string Entity, string Key)>();
        if (blocks.ValueKind != JsonValueKind.Array)
        {
            return fields;
        }

        for (var index = 0; index < blocks.GetArrayLength() && index < PrintTemplateRules.MaxBlocks; index++)
        {
            if (PrintJson.Get(blocks[index], "props") is not { } props)
            {
                continue;
            }

            fields.AddRange(PrintJson.Texts(props, "custom_fields", []).Select(k => (CustomFieldEntities.Customer, k)));
            var html = PrintJson.Text(props, "html");
            fields.AddRange(DocumentFieldPattern.Matches(html).Select(m => (documentType, m.Groups["key"].Value)));
            fields.AddRange(CustomerFieldPattern.Matches(html).Select(m => (CustomFieldEntities.Customer, m.Groups["key"].Value)));
        }

        return [.. fields.Distinct()];
    }
}
