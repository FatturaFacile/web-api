// <copyright file="ChartTemplateReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Templates;

/// <summary>
/// Reads the stored JSON of a chart template into a <see cref="ChartTemplateDefinition"/>. The reader is lenient like the
/// Laravel handlers: a missing flag takes its default, and a number is accepted where a string is expected.
/// </summary>
public static class ChartTemplateReader
{
    /// <summary>
    /// Gets the languages of the template texts, in the order they are tried after the requested language.
    /// </summary>
    public static IReadOnlyList<string> Languages { get; } = ["it", "en", "de", "fr"];

    /// <summary>
    /// Reads a template.
    /// </summary>
    /// <param name="template">The stored template.</param>
    /// <returns>The definition.</returns>
    /// <exception cref="JsonException">A stored JSON text is not valid.</exception>
    public static ChartTemplateDefinition Read(ChartAccountTemplate template)
    {
        ArgumentNullException.ThrowIfNull(template);
        using var texts = JsonDocument.Parse(template.TextsJson);
        using var nodes = JsonDocument.Parse(template.NodesJson);
        using var mappings = JsonDocument.Parse(string.IsNullOrWhiteSpace(template.DefaultMappingsJson) ? "[]" : template.DefaultMappingsJson);
        return new ChartTemplateDefinition(
            template.Key,
            template.Standard,
            template.Country,
            template.Currency,
            ReadTexts(texts.RootElement),
            [.. Items(nodes.RootElement).Select(ReadNode)],
            [.. Items(mappings.RootElement).Select(ReadMapping)]);
    }

    /// <summary>
    /// Resolves a language of the template texts.
    /// </summary>
    /// <param name="language">The two-letter language, or <see langword="null"/>.</param>
    /// <returns>The language when it is one of <see cref="Languages"/>, otherwise "it".</returns>
    public static string ResolveLanguage(string? language) =>
        Languages.FirstOrDefault(l => string.Equals(l, language, StringComparison.Ordinal)) ?? "it";

    /// <summary>
    /// Picks the text of a language, falling back to Italian, then English, then the supplied value.
    /// </summary>
    /// <param name="values">The texts by language.</param>
    /// <param name="language">The wanted language.</param>
    /// <param name="fallback">The value used when no language has a text.</param>
    /// <returns>The text.</returns>
    public static string? Localize(IReadOnlyDictionary<string, string> values, string language, string? fallback)
    {
        ArgumentNullException.ThrowIfNull(values);
        return values.GetValueOrDefault(language) ?? values.GetValueOrDefault("it") ?? values.GetValueOrDefault("en") ?? fallback;
    }

    private static List<JsonElement> Items(JsonElement array)
    {
        var items = new List<JsonElement>();
        if (array.ValueKind == JsonValueKind.Array)
        {
            for (var index = 0; index < array.GetArrayLength(); index++)
            {
                items.Add(array[index]);
            }
        }

        return items;
    }

    private static string? Text(JsonElement element, string name)
    {
        string? text = null;
        if (element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out var value))
        {
            if (value.ValueKind == JsonValueKind.String)
            {
                text = value.GetString();
            }
            else if (value.ValueKind == JsonValueKind.Number)
            {
                text = value.GetRawText();
            }
        }

        return text;
    }

    private static Dictionary<string, JsonElement> Properties(JsonElement element) =>
        element.Deserialize<Dictionary<string, JsonElement>>() ?? [with(StringComparer.Ordinal)];

    private static bool Flag(JsonElement element, string name, bool fallback) =>
        element.TryGetProperty(name, out var value) && value.ValueKind is JsonValueKind.True or JsonValueKind.False
            ? value.GetBoolean()
            : fallback;

    private static Dictionary<string, string> TextMap(JsonElement element, string name)
    {
        var map = new Dictionary<string, string>(StringComparer.Ordinal);
        if (element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.Object)
        {
            foreach (var (key, item) in Properties(value))
            {
                if (item.ValueKind == JsonValueKind.String)
                {
                    map[key] = item.GetString()!;
                }
            }
        }

        return map;
    }

    private static Dictionary<string, ChartTemplateText> ReadTexts(JsonElement root)
    {
        var texts = new Dictionary<string, ChartTemplateText>(StringComparer.Ordinal);
        if (root.ValueKind == JsonValueKind.Object)
        {
            foreach (var (language, item) in Properties(root))
            {
                if (item.ValueKind == JsonValueKind.Object)
                {
                    texts[language] = new ChartTemplateText(
                        Text(item, "name"),
                        Text(item, "subtitle"),
                        Text(item, "statutory_reference"));
                }
            }
        }

        return texts;
    }

    private static ChartTemplateNode ReadNode(JsonElement node)
    {
        List<string>? currencies = null;
        if (node.TryGetProperty("allowed_currencies", out var allowed) && allowed.ValueKind == JsonValueKind.Array)
        {
            currencies = [.. Items(allowed).Where(c => c.ValueKind == JsonValueKind.String).Select(c => c.GetString()!)];
        }

        var parent = Text(node, "parent_code");
        return new ChartTemplateNode(
            Text(node, "code") ?? string.Empty,
            TextMap(node, "names"),
            TextMap(node, "descriptions"),
            Text(node, "type") ?? LedgerAccountTypes.Asset,
            Text(node, "normal_balance") ?? NormalBalances.Debit,
            string.IsNullOrEmpty(parent) ? null : parent,
            Flag(node, "is_postable", fallback: true),
            Text(node, "reporting_class"),
            Text(node, "reconciliation_type"),
            Flag(node, "open_items_enabled", fallback: false),
            currencies,
            Text(node, "statutory_code"));
    }

    private static ChartTemplateMapping ReadMapping(JsonElement mapping)
    {
        var allocation = decimal.TryParse(Text(mapping, "allocation_percentage"), NumberStyles.Float, CultureInfo.InvariantCulture, out var parsed)
            ? parsed
            : LedgerAccountMapping.FullAllocation;
        return new ChartTemplateMapping(
            Text(mapping, "source_code") ?? string.Empty,
            Text(mapping, "target_code") ?? string.Empty,
            Text(mapping, "target_name"),
            Text(mapping, "target_standard") ?? string.Empty,
            Text(mapping, "mapping_type") ?? MappingTypes.Direct,
            Flag(mapping, "is_bidirectional", fallback: true),
            allocation,
            Text(mapping, "notes"));
    }
}
