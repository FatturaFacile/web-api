// <copyright file="CadPayloadParser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using FatturaFacile.Application.Plm.Common;

namespace FatturaFacile.Application.Plm.CadImports;

/// <summary>Reads CAD bills of materials in XML, CSV or STEP (ISO 10303-21 PRODUCT) form.</summary>
public static partial class CadPayloadParser
{
    private static readonly string[] Truthy = ["1", "true", "yes"];

    private static readonly string[] XmlElements = ["part", "component", "item", "bom_line"];

    [GeneratedRegex(@"#\d+\s*=\s*PRODUCT\s*\(\s*'(?<code>[^']+)'\s*,\s*'(?<name>[^']*)'", RegexOptions.CultureInvariant | RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 2000)]
    private static partial Regex StepProduct { get; }

    /// <summary>Parses a payload.</summary>
    /// <param name="payload">The payload.</param>
    /// <param name="format">The format: xml, csv, step or stp; detected when empty.</param>
    /// <returns>The normalized parts.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The payload is empty, invalid or has no usable part.</exception>
    public static IReadOnlyList<CadPart> Parse(string? payload, string? format)
    {
        var text = payload?.Trim() ?? string.Empty;
        if (text.Length == 0)
        {
            throw PlmErrors.CadEmptyPayload();
        }

        var detected = string.IsNullOrWhiteSpace(format) ? Detect(text) : format.Trim().ToLowerInvariant();
        return CadPartRules.Normalize(detected switch
        {
            "xml" => Xml(text),
            "step" or "stp" => Step(text),
            _ => Csv(text),
        });
    }

    private static string Detect(string text) => text[0] switch
    {
        '<' => "xml",
        _ when text.Contains("ISO-10303-21", StringComparison.Ordinal) || text.Contains("NEXT_ASSEMBLY_USAGE_OCCURRENCE", StringComparison.Ordinal) => "step",
        _ => "csv",
    };

    private static IEnumerable<CadPart> Xml(string text)
    {
        XDocument document;
        try
        {
            using var source = new StringReader(text);
            using var reader = XmlReader.Create(source, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null });
            document = XDocument.Load(reader);
        }
        catch (XmlException)
        {
            throw PlmErrors.CadInvalidXml();
        }

        return document.Descendants()
            .Where(e => Array.IndexOf(XmlElements, e.Name.LocalName) >= 0)
            .Select(e => Part(name => e.Element(name)?.Value ?? e.Attribute(name)?.Value));
    }

    private static IEnumerable<CadPart> Csv(string text)
    {
        var lines = text.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries).Where(l => !string.IsNullOrWhiteSpace(l)).ToList();
        var separator = lines[0].Contains(';', StringComparison.Ordinal) ? ';' : ',';
        var headers = Cells(lines[0], separator).ConvertAll(h => h.Trim().ToLowerInvariant());
        return lines.Skip(1).Select(line =>
        {
            var cells = Cells(line, separator);
            return Part(name => headers.IndexOf(name) is var index && index >= 0 && index < cells.Count ? cells[index] : null);
        });
    }

    private static List<string> Cells(string line, char separator)
    {
        List<string> cells = [];
        var cell = new System.Text.StringBuilder();
        var quoted = false;
        var closed = false;
        foreach (var c in line)
        {
            if (c == '"')
            {
                // A quote that follows a closing quote is an escaped quote inside the field.
                if (!quoted && closed)
                {
                    _ = cell.Append('"');
                }

                closed = quoted;
                quoted = !quoted;
                continue;
            }

            closed = false;
            if (c == separator && !quoted)
            {
                cells.Add(cell.ToString());
                _ = cell.Clear();
            }
            else
            {
                _ = cell.Append(c);
            }
        }

        cells.Add(cell.ToString());
        return cells;
    }

    private static IEnumerable<CadPart> Step(string text)
    {
        foreach (Match match in StepProduct.Matches(text))
        {
            var code = match.Groups["code"].Value.Trim();
            yield return new CadPart { ItemCode = code, Name = match.Groups["name"].Value, DrawingNumber = "DWG-" + code };
        }
    }

    private static CadPart Part(Func<string, string?> field)
    {
        string? First(params string[] names) => names.Select(field).FirstOrDefault(v => !string.IsNullOrWhiteSpace(v))?.Trim();

        return new CadPart
        {
            ItemCode = First("item_code", "part_number", "code") ?? string.Empty,
            Name = First("name", "description") ?? string.Empty,
            Quantity = Number(First("quantity", "qty"), 1m),
            Uom = First("uom") ?? "PCS",
            UnitCost = Number(First("unit_cost", "cost"), 0m),
            Level = (int)Math.Clamp(Number(First("level"), 1m), 1m, 25m),
            ParentCode = First("parent_code"),
            DrawingNumber = First("drawing_number"),
            RohsCompliant = Flag(First("rohs_compliant")),
            ReachCompliant = Flag(First("reach_compliant")),
            ConflictMineralsCompliant = Flag(First("conflict_minerals_compliant")),
        };
    }

    private static decimal Number(string? text, decimal fallback) =>
        decimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var value) ? value : fallback;

    private static bool Flag(string? text) =>
        text is null || Array.Exists(Truthy, value => text.Equals(value, StringComparison.OrdinalIgnoreCase));
}
