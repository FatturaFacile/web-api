// <copyright file="OverrideFileWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Xml.Linq;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Writes the export files of company texts.</summary>
public static class OverrideFileWriter
{
    private static readonly JsonSerializerOptions Indented = new() { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
    private static readonly string[] Header = ["locale", "key", "module", "source", "target"];

    /// <summary>Writes the CSV file (UTF-8 with BOM).</summary>
    /// <param name="rows">The rows.</param>
    /// <returns>The content.</returns>
    public static byte[] Csv(IReadOnlyList<OverrideFileRow> rows) =>
        [.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(TranslationSheet.ToCsv(Header, rows.Select(r => new[] { r.Locale, r.Key, r.Module, r.Source, r.Target })))];

    /// <summary>Writes the JSON file.</summary>
    /// <param name="tenantId">The company.</param>
    /// <param name="exportedAt">The moment.</param>
    /// <param name="rows">The rows.</param>
    /// <returns>The content.</returns>
    public static byte[] Json(Guid tenantId, DateTime exportedAt, IReadOnlyList<OverrideFileRow> rows)
    {
        var locales = rows.GroupBy(r => r.Locale, StringComparer.Ordinal).ToDictionary(
            g => g.Key,
            g => g.ToDictionary(
                r => r.Key,
                r => new Dictionary<string, string>(StringComparer.Ordinal) { ["source"] = r.Source, ["target"] = r.Target, ["module"] = r.Module },
                StringComparer.Ordinal),
            StringComparer.Ordinal);
        var document = new Dictionary<string, object>(StringComparer.Ordinal) { ["tenant_id"] = tenantId, ["exported_at"] = exportedAt, ["locales"] = locales };
        return JsonSerializer.SerializeToUtf8Bytes(document, Indented);
    }

    /// <summary>Writes an XLIFF 1.2 or 2.0 file; the source is the system text, the target the company text.</summary>
    /// <param name="version">"1.2" or "2.0".</param>
    /// <param name="targetLocale">The target locale of an XLIFF 2.0 file.</param>
    /// <param name="rows">The rows.</param>
    /// <returns>The content.</returns>
    public static byte[] Xliff(string version, string targetLocale, IReadOnlyList<OverrideFileRow> rows)
    {
        var second = string.Equals(version, "2.0", StringComparison.Ordinal);
        XNamespace ns = "urn:oasis:names:tc:xliff:document:" + (second ? "2.0" : "1.2");
        var root = new XElement(ns + "xliff", new XAttribute("version", second ? "2.0" : "1.2"));
        if (second)
        {
            root.Add(
                new XAttribute("srcLang", "en-US"),
                new XAttribute("trgLang", targetLocale),
                new XElement(
                    ns + "file",
                    new XAttribute("id", "tenant-translations"),
                    rows.Select(r => new XElement(
                        ns + "unit",
                        new XAttribute("id", r.Key),
                        new XElement(ns + "segment", new XElement(ns + "source", r.Source), new XElement(ns + "target", r.Target))))));
        }
        else
        {
            root.Add(rows.GroupBy(r => r.Locale, StringComparer.Ordinal).Select(g => new XElement(
                ns + "file",
                new XAttribute("original", "tenant-translations"),
                new XAttribute("datatype", "plaintext"),
                new XAttribute("source-language", "en-US"),
                new XAttribute("target-language", g.Key),
                new XElement(
                    ns + "body",
                    g.Select(r => new XElement(
                        ns + "trans-unit",
                        new XAttribute("id", r.Key),
                        new XAttribute("resname", r.Key),
                        new XElement(ns + "source", r.Source),
                        new XElement(ns + "target", r.Target)))))));
        }

        return Encoding.UTF8.GetBytes("<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n" + root);
    }
}
