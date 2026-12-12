// <copyright file="ShippingAddressParser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.RegularExpressions;

namespace FatturaFacile.Application.Wms.Pallets;

/// <summary>
/// Reads country and postal code out of a shipping address, a JSON object or free text.
/// </summary>
public static partial class ShippingAddressParser
{
    [GeneratedRegex(@"\b(?<code>[A-Za-z]{2})\s*$", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex CountryPattern { get; }

    [GeneratedRegex(@"\b(?<code>\d{4,5})\b", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex PostalPattern { get; }

    /// <summary>Parses an address.</summary>
    /// <param name="address">The address.</param>
    /// <returns>The parts found.</returns>
    public static ParsedAddress Parse(string? address)
    {
        if (string.IsNullOrWhiteSpace(address))
        {
            return new ParsedAddress(Country: null, PostalCode: null);
        }

        if (address.TrimStart() is ['{', ..] && Structured(address) is { } structured)
        {
            return structured;
        }

        var country = CountryPattern.Match(address.Trim());
        var postal = PostalPattern.Match(address);
        return new ParsedAddress(
            country.Success ? country.Groups["code"].Value.ToUpperInvariant() : null,
            postal.Success ? postal.Groups["code"].Value : null);
    }

    private static ParsedAddress? Structured(string address)
    {
        try
        {
            using var document = JsonDocument.Parse(address);
            var root = document.RootElement;
            return new ParsedAddress(
                Pick(root, "country_code", "country", "nation")?.ToUpperInvariant(),
                Pick(root, "postal_code", "postcode", "zip", "cap"));
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static string? Pick(JsonElement root, params string[] keys) =>
        keys.Select(key => root.TryGetProperty(key, out var value) && value.ValueKind is JsonValueKind.String or JsonValueKind.Number ? value.ToString().Trim() : null)
            .FirstOrDefault(value => !string.IsNullOrEmpty(value));
}
