// <copyright file="ShippingAddressParser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.RegularExpressions;

namespace FatturaFacile.Application.Wms.PickingWaveRules;

/// <summary>
/// Country, postal code and zone of the free-form shipping address of a sales order (Laravel "ShippingAddressParser"). The address is
/// either a JSON object (country, postal_code, zone keys) or text whose last token is the ISO country code and which contains a 4 or 5
/// digit postal code.
/// </summary>
public static partial class ShippingAddressParser
{
    private const int TimeoutMilliseconds = 1000;
    private static readonly string[] CountryKeys = ["country_code", "country", "nation"];
    private static readonly string[] PostalKeys = ["postal_code", "postcode", "zip", "cap"];
    private static readonly string[] ZoneKeys = ["zone", "shipping_zone"];

    [GeneratedRegex(@"\b(?<country>[A-Za-z]{2})\s*$", RegexOptions.ExplicitCapture, TimeoutMilliseconds)]
    private static partial Regex CountryPattern { get; }

    [GeneratedRegex(@"\b(?<postal>\d{4,5})\b", RegexOptions.ExplicitCapture, TimeoutMilliseconds)]
    private static partial Regex PostalPattern { get; }

    /// <summary>Reads the destination of an address.</summary>
    /// <param name="address">The address.</param>
    /// <returns>The country (upper case), the postal code and the zone, each null when not found.</returns>
    public static ParsedAddress Parse(string? address)
    {
        if (string.IsNullOrWhiteSpace(address))
        {
            return ParsedAddress.Empty;
        }

        if (TryParseJson(address, out var parsed))
        {
            return parsed;
        }

        var country = CountryPattern.Match(address.Trim());
        var postal = PostalPattern.Match(address);
        return new ParsedAddress(
            country.Success ? country.Groups["country"].Value.ToUpperInvariant() : null,
            postal.Success ? postal.Groups["postal"].Value : null,
            Zone: null);
    }

    /// <summary>Tells whether an address passes the destination criteria of a rule (empty criteria pass everything).</summary>
    /// <param name="address">The address.</param>
    /// <param name="countries">The countries to keep.</param>
    /// <param name="postalPrefixes">The postal code prefixes to keep.</param>
    /// <param name="zone">The zone to keep.</param>
    /// <returns>True when the address passes.</returns>
    public static bool Matches(string? address, IReadOnlyList<string> countries, IReadOnlyList<string> postalPrefixes, string? zone)
    {
        ArgumentNullException.ThrowIfNull(countries);
        ArgumentNullException.ThrowIfNull(postalPrefixes);
        if (countries.Count == 0 && postalPrefixes.Count == 0 && string.IsNullOrEmpty(zone))
        {
            return true;
        }

        var parsed = Parse(address);
        return MatchesCountry(parsed, countries) && MatchesPostal(parsed, postalPrefixes) && MatchesZone(parsed, zone);
    }

    private static bool MatchesCountry(ParsedAddress parsed, IReadOnlyList<string> countries) =>
        countries.Count == 0 || countries.Select(c => c.ToUpperInvariant()).Contains(parsed.Country ?? string.Empty, StringComparer.Ordinal);

    private static bool MatchesPostal(ParsedAddress parsed, IReadOnlyList<string> prefixes)
    {
        var postal = parsed.PostalCode ?? string.Empty;
        return prefixes.Count == 0 || prefixes.Any(prefix => prefix.Length > 0 && postal.StartsWith(prefix, StringComparison.Ordinal));
    }

    private static bool MatchesZone(ParsedAddress parsed, string? zone)
    {
        if (string.IsNullOrEmpty(zone))
        {
            return true;
        }

        var candidate = parsed.Zone ?? parsed.Country;
        return candidate is not null && string.Equals(candidate, zone, StringComparison.OrdinalIgnoreCase);
    }

    private static bool TryParseJson(string address, out ParsedAddress parsed)
    {
        parsed = ParsedAddress.Empty;
        try
        {
            using var document = JsonDocument.Parse(address);
            var root = document.RootElement;
            if (root.ValueKind == JsonValueKind.Array)
            {
                return true;
            }

            if (root.ValueKind != JsonValueKind.Object)
            {
                return false;
            }

            parsed = new ParsedAddress(Pick(root, CountryKeys)?.ToUpperInvariant(), Pick(root, PostalKeys), Pick(root, ZoneKeys));
            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }

    private static string? Pick(JsonElement root, string[] keys)
    {
        foreach (var key in keys)
        {
            if (root.TryGetProperty(key, out var value) && Scalar(value) is { Length: > 0 } text)
            {
                return text;
            }
        }

        return null;
    }

    private static string? Scalar(JsonElement value)
    {
        string? text = null;
        if (value.ValueKind == JsonValueKind.String)
        {
            text = value.GetString();
        }
        else if (value.ValueKind == JsonValueKind.Number)
        {
            text = value.GetRawText();
        }
        else if (value.ValueKind == JsonValueKind.True)
        {
            text = "1";
        }

        return text?.Trim();
    }
}
