// <copyright file="OverrideFileParser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Xml;
using System.Xml.Linq;
using FatturaFacile.Application.Budgeting.Exchange;
using FatturaFacile.Application.Exceptions;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Reads import files of company texts (JSON, XLIFF, CSV).</summary>
public static class OverrideFileParser
{
    /// <summary>The largest number of rows accepted.</summary>
    public const int MaxRows = 20_000;

    private static readonly string[] Units = ["trans-unit", "unit"];

    /// <summary>Reads the rows of a file.</summary>
    /// <param name="format">"json", "csv" or "xliff".</param>
    /// <param name="content">The content.</param>
    /// <returns>The texts.</returns>
    /// <exception cref="RequestValidationException">The file cannot be read.</exception>
    public static IReadOnlyList<OverrideItem> Parse(string format, ReadOnlyMemory<byte> content)
    {
        var text = Encoding.UTF8.GetString(content.Span).TrimStart('\uFEFF');
        IReadOnlyList<OverrideItem> rows;
        try
        {
            rows = format switch
            {
                "json" => Json(text),
                "xliff" => Xliff(text),
                _ => Csv(text),
            };
        }
        catch (Exception exception) when (exception is JsonException or XmlException or InvalidDataException or InvalidOperationException)
        {
            throw Invalid("The file is malformed.");
        }

        return rows.Count <= MaxRows ? rows : throw Invalid("The file has at most 20000 rows.");
    }

    private static RequestValidationException Invalid(string message) => RequestValidationException.ForField("file", message);

    private static string? Text(JsonNode? element, params string[] names) =>
        names.Select(n => (element as JsonObject)?[n]).OfType<JsonValue>().Select(v => v.GetValueKind() == JsonValueKind.String ? v.GetValue<string>() : null).FirstOrDefault(v => v is not null);

    private static List<OverrideItem> Json(string text)
    {
        var root = JsonNode.Parse(text);
        return (root as JsonObject)?["locales"] is JsonObject locales
            ? [.. locales.SelectMany(locale => locale.Value!.AsObject().Select(entry => FromLocale(locale.Key, entry.Key, entry.Value)))]
            : [.. root!.AsArray().Select(item => new OverrideItem(Text(item, "resource_key", "key"), Text(item, "locale_code", "locale"), Text(item, "value", "target", "custom_tenant_value")))];
    }

    private static OverrideItem FromLocale(string locale, string key, JsonNode? entry) =>
        new(key, locale, entry is JsonValue value ? value.ToString() : Text(entry, "target", "value"));

    private static List<OverrideItem> Xliff(string text)
    {
        // A document type declaration is how entity expansion attacks are written: it is refused.
        using var source = new StringReader(text);
        using var reader = XmlReader.Create(source, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null });
        var root = XDocument.Load(reader).Root!;
        var rows = new List<OverrideItem>();
        foreach (var file in root.Descendants().Where(e => string.Equals(e.Name.LocalName, "file", StringComparison.Ordinal)))
        {
            var locale = file.Attribute("target-language")?.Value ?? file.Attribute("trgLang")?.Value ?? root.Attribute("trgLang")?.Value;
            foreach (var unit in file.Descendants().Where(e => Units.Contains(e.Name.LocalName, StringComparer.Ordinal)))
            {
                var key = unit.Attribute("id")?.Value ?? unit.Attribute("resname")?.Value;
                var target = unit.Descendants().FirstOrDefault(e => string.Equals(e.Name.LocalName, "target", StringComparison.Ordinal));
                if (target is not null)
                {
                    rows.Add(new OverrideItem(key, locale, target.Value));
                }
            }
        }

        return rows;
    }

    private static List<OverrideItem> Csv(string text)
    {
        var end = text.IndexOf('\n', StringComparison.Ordinal);
        var first = end < 0 ? text : text[..end];
        var delimiter = first.Split(';').Length > first.Split(',').Length ? ';' : ',';
        var sheet = BudgetCsvReader.ReadText(text, delimiter, MaxRows + 2);
        if (sheet.Count == 0)
        {
            throw Invalid("The file is empty.");
        }

        var columns = sheet[0].Cells.Select(c => c.Trim()).ToList();
        int Column(params string[] names) => columns.FindIndex(c => names.Contains(c, StringComparer.OrdinalIgnoreCase));
        var locale = Column("locale", "locale_code");
        var key = Column("key", "resource_key");
        var value = Column("target", "value", "custom_tenant_value");
        if (locale < 0 || key < 0 || value < 0)
        {
            throw Invalid("The file needs the columns locale, key and target.");
        }

        var width = Math.Max(locale, Math.Max(key, value));
        return
        [
            .. sheet.Skip(1)
                .Where(line => line.Cells.Count > width)
                .Select(line => new OverrideItem(line.Cells[key].Trim(), line.Cells[locale].Trim(), TranslationSheet.Unguard(line.Cells[value]))),
        ];
    }
}
