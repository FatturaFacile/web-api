// <copyright file="ScanCodeDecoder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Wms.LoadUnits;

namespace FatturaFacile.Application.Wms.Scanning.Decoding;

/// <summary>
/// Recognises what a scanned text is: RFID tag, pharmaceutical code, GS1 element string or digital link, JSON, EAN/SSCC or plain code.
/// </summary>
public static partial class ScanCodeDecoder
{
    private static readonly Dictionary<string, string> Symbologies = new(StringComparer.Ordinal)
    {
        ["C1"] = "gs1_128",
        ["C0"] = "code128",
        ["C2"] = "code128",
        ["d2"] = "gs1_datamatrix",
        ["d1"] = "datamatrix",
        ["Q3"] = "gs1_qr",
        ["Q1"] = "qr",
        ["Q2"] = "qr",
        ["e0"] = "gs1_databar",
        ["E0"] = "ean13",
        ["E4"] = "ean8",
        ["A0"] = "code39",
        ["I1"] = "itf14",
        ["I0"] = "itf",
    };

    private static readonly string[] Gs1Carriers = ["gs1_128", "gs1_datamatrix", "gs1_qr", "gs1_databar"];

    private static readonly (string Key, string[] Names)[] JsonAliases =
    [
        ("gtin", ["gtin", "ean"]), ("sku", ["sku", "item"]), ("lot", ["lot", "batch"]), ("serial", ["serial", "sn"]),
        ("location", ["bin", "location"]), ("sscc", ["sscc"]), ("expiry_date", ["expiry", "expiry_date", "expires"]), ("count", ["qty", "quantity"]),
    ];

    [GeneratedRegex(@"^\(\d{2,4}\)", RegexOptions.None, matchTimeoutMilliseconds: 500)]
    private static partial Regex BracketStart { get; }

    /// <summary>Decodes a scan.</summary>
    /// <param name="raw">The text.</param>
    /// <param name="today">The day that places two-digit years in their century.</param>
    /// <returns>The decoded scan.</returns>
    public static DecodedScan Decode(string raw, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(raw);
        var separator = Gs1Catalog.GroupSeparator.ToString();
        var text = raw.Replace("<GS>", separator, StringComparison.Ordinal)
            .Replace("{GS}", separator, StringComparison.Ordinal)
            .Replace("^]", separator, StringComparison.Ordinal)
            .Trim(' ', '\t', '\r', '\n');
        string? identifier = null;
        var symbology = "unknown";
        if (text.Length >= 3 && text[0] == ']' && char.IsAsciiLetterOrDigit(text[1]) && char.IsAsciiLetterOrDigit(text[2]))
        {
            identifier = text[..3];
            symbology = Symbologies.GetValueOrDefault(text.Substring(1, 2), "unknown");
            text = text[3..].Trim(' ', '\t', '\r', '\n');
        }

        var basis = new DecodedScan { Raw = raw, Normalized = text, SymbologyIdentifier = identifier, Symbology = symbology };
        return text.Length == 0 ? basis with { Errors = ["empty"] } : Classify(basis, today);
    }

    private static Dictionary<string, string> Map(params (string Key, string? Value)[] values) =>
        values.Where(v => !string.IsNullOrEmpty(v.Value)).ToDictionary(v => v.Key, v => v.Value!, StringComparer.Ordinal);

    private static DecodedScan Classify(DecodedScan basis, DateOnly today) =>
        EpcDecoder.Decode(basis.Normalized) is { } epc
            ? basis with
            {
                Symbology = "epc_rfid",
                Kind = "epc",
                Epc = epc,
                Attributes = Map(("gtin", epc.Gtin), ("serial", epc.Serial), ("sscc", epc.Sscc)),
            }
            : Pharma(basis) ?? Gs1(basis, today) ?? Url(basis, today) ?? Json(basis) ?? Numeric(basis) ?? basis;

    private static DecodedScan? Pharma(DecodedScan scan)
    {
        var text = scan.Normalized;
        if (text.Length != AicCode.Length + 1 || text[0] != 'A' || !text.Skip(1).All(char.IsAsciiDigit))
        {
            return null;
        }

        var aic = text[1..];
        var symbology = string.Equals(scan.Symbology, "unknown", StringComparison.Ordinal) ? "code39" : scan.Symbology;
        var valid = AicCode.IsValid(aic);
        var declared = string.Equals(symbology, "code39", StringComparison.Ordinal) && scan.SymbologyIdentifier is not null;
        var attributes = valid ? Map(("aic", aic), ("gtin", AicCode.ToGtin14(aic))) : Map();
        IReadOnlyList<string> errors = valid ? [] : ["check_digit:aic"];
        return !valid && !declared
            ? null
            : scan with
            {
                Symbology = symbology,
                Kind = "aic",
                Attributes = attributes,
                Errors = errors,
            };
    }

    private static bool LooksLikeGs1(string text, DateOnly today)
    {
        if (BracketStart.IsMatch(text) || text.Contains(Gs1Catalog.GroupSeparator, StringComparison.Ordinal))
        {
            return true;
        }

        if (text.Length < 16 || !char.IsAsciiDigit(text[0]) || !char.IsAsciiDigit(text[1]) || Gs1Catalog.MatchPrefix(text) is null)
        {
            return false;
        }

        var (elements, errors) = Gs1ElementParser.Parse(text, today);
        return errors.Count == 0 && elements.Any(e => string.Equals(e.Key, "gtin", StringComparison.Ordinal) || string.Equals(e.Key, "sscc", StringComparison.Ordinal));
    }

    private static DecodedScan? Gs1(DecodedScan scan, DateOnly today)
    {
        var carrier = Gs1Carriers.Contains(scan.Symbology, StringComparer.Ordinal);
        if (!carrier && !LooksLikeGs1(scan.Normalized, today))
        {
            return null;
        }

        var (elements, errors) = Gs1ElementParser.Parse(scan.Normalized, today);
        var unreadable = elements.Count == 0 && (errors.Count == 0 || !BracketStart.IsMatch(scan.Normalized));
        return unreadable ? null : scan with { Kind = "gs1", IsGs1 = true, Elements = elements, Errors = errors, Attributes = Attributes(elements) };
    }

    private static Dictionary<string, string> Attributes(IReadOnlyList<Gs1Element> elements)
    {
        var attributes = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var element in elements.Where(e => e.Valid))
        {
            _ = attributes.TryAdd(Gs1Catalog.InternalRoles.GetValueOrDefault(element.Ai, element.Key), element.Value);
        }

        var aic = elements.Where(e => e.Valid && string.Equals(e.Ai, "01", StringComparison.Ordinal)).Select(e => AicCode.FromGtin(e.Value)).FirstOrDefault(a => a is not null);
        if (aic is not null)
        {
            attributes["aic"] = aic;
        }

        return attributes;
    }

    private static DecodedScan? Url(DecodedScan scan, DateOnly today)
    {
        var text = scan.Normalized;
        if (!text.StartsWith("http://", StringComparison.OrdinalIgnoreCase) && !text.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        var pairs = new Dictionary<string, string>(StringComparer.Ordinal);
        if (Uri.TryCreate(text, UriKind.Absolute, out var uri))
        {
            // GS1 Digital Link: /01/{gtin}/10/{lot}/21/{serial}?17=270630
            var segments = uri.AbsolutePath.Split('/', StringSplitOptions.RemoveEmptyEntries);
            for (var index = 0; index + 1 < segments.Length; index++)
            {
                if (Gs1Catalog.All.ContainsKey(segments[index]))
                {
                    pairs[segments[index]] = Uri.UnescapeDataString(segments[index + 1]);
                }
            }

            foreach (var part in uri.Query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries))
            {
                var split = part.Split('=', 2);
                if (split.Length == 2 && Gs1Catalog.All.ContainsKey(split[0]))
                {
                    pairs[split[0]] = Uri.UnescapeDataString(split[1]);
                }
            }
        }

        if (!pairs.ContainsKey("01") && !pairs.ContainsKey("00"))
        {
            return scan with { Kind = "url", Attributes = Map(("url", text)) };
        }

        var (elements, errors) = Gs1ElementParser.Parse(string.Concat(pairs.Select(p => $"({p.Key}){p.Value}")), today);
        return scan with { Symbology = "gs1_digital_link", Kind = "gs1", IsGs1 = true, Elements = elements, Errors = errors, Attributes = Attributes(elements) };
    }

    private static DecodedScan? Json(DecodedScan scan)
    {
        if (scan.Normalized is not ['{', ..])
        {
            return null;
        }

        try
        {
            using var document = JsonDocument.Parse(scan.Normalized);
            var attributes = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var (key, names) in JsonAliases)
            {
                foreach (var name in names)
                {
                    if (document.RootElement.TryGetProperty(name, out var value)
                        && value.ValueKind is JsonValueKind.String or JsonValueKind.Number
                        && value.ToString() is { Length: > 0 } found)
                    {
                        attributes[key] = found;
                        break;
                    }
                }
            }

            var symbology = string.Equals(scan.Symbology, "unknown", StringComparison.Ordinal) ? "qr" : scan.Symbology;
            return scan with { Symbology = symbology, Kind = "json", Attributes = attributes };
        }
        catch (JsonException)
        {
            return scan with { Errors = ["malformed_json"] };
        }
    }

    private static DecodedScan? Numeric(DecodedScan scan)
    {
        var text = scan.Normalized;
        var kind = text.Length switch { 8 => "ean8", 12 => "upca", 13 => "ean13", 14 => "gtin14", 18 => "sscc", _ => null };
        if (kind is null || !text.All(char.IsAsciiDigit))
        {
            return null;
        }

        var valid = LoadUnitIdentifiers.CheckDigit(text[..^1]) == text[^1] - '0';
        var key = string.Equals(kind, "sscc", StringComparison.Ordinal) ? "sscc" : "gtin";
        var aic = valid && string.Equals(key, "gtin", StringComparison.Ordinal) ? AicCode.FromGtin(text) : null;
        return scan with
        {
            Symbology = string.Equals(scan.Symbology, "unknown", StringComparison.Ordinal) ? kind : scan.Symbology,
            Kind = kind,
            Attributes = Map((key, text), ("aic", aic)),
            Warnings = valid ? [] : ["check_digit"],
        };
    }
}
