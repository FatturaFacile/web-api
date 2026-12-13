// <copyright file="Gs1Catalog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.Wms.Scanning.Decoding;

/// <summary>
/// The GS1 application identifiers the scanner understands.
/// </summary>
public static class Gs1Catalog
{
    /// <summary>The group separator (FNC1).</summary>
    public const char GroupSeparator = '\u001d';

    /// <summary>Gets the meaning of the company internal identifiers.</summary>
    public static IReadOnlyDictionary<string, string> InternalRoles { get; } = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["90"] = "internal_sku",
        ["91"] = "location",
        ["92"] = "internal_sku",
        ["93"] = "location",
    };

    /// <summary>Gets every identifier.</summary>
    public static IReadOnlyDictionary<string, Gs1Definition> All { get; } = Build();

    /// <summary>Finds the identifier a text starts with.</summary>
    /// <param name="text">The element string.</param>
    /// <returns>The identifier, or <see langword="null"/>.</returns>
    public static string? MatchPrefix(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        for (var length = 4; length >= 2; length--)
        {
            if (text.Length >= length && All.ContainsKey(text[..length]))
            {
                return text[..length];
            }
        }

        return null;
    }

    private static Dictionary<string, Gs1Definition> Build()
    {
        var map = new Dictionary<string, Gs1Definition>(StringComparer.Ordinal);
        void Fixed(string ai, string kind, int length, string key) => map[ai] = new Gs1Definition(kind, length, length, key, Unit: null);
        void Variable(string ai, string kind, int max, string key) => map[ai] = new Gs1Definition(kind, Length: null, max, key, Unit: null);

        Fixed("00", "numeric", 18, "sscc");
        Fixed("01", "numeric", 14, "gtin");
        Fixed("02", "numeric", 14, "content_gtin");
        Variable("10", "alnum", 20, "lot");
        Fixed("11", "date", 6, "production_date");
        Fixed("13", "date", 6, "packaging_date");
        Fixed("15", "date", 6, "best_before_date");
        Fixed("16", "date", 6, "sell_by_date");
        Fixed("17", "date", 6, "expiry_date");
        Fixed("20", "numeric", 2, "variant");
        Variable("21", "alnum", 20, "serial");
        Variable("30", "numeric", 8, "count");
        Variable("37", "numeric", 8, "count");
        Variable("240", "alnum", 30, "additional_id");
        Variable("241", "alnum", 30, "customer_part_number");
        Variable("400", "alnum", 30, "customer_po");
        Fixed("410", "numeric", 13, "ship_to_gln");
        Fixed("414", "numeric", 13, "location_gln");
        Fixed("415", "numeric", 13, "pay_to_gln");
        Variable("420", "alnum", 20, "ship_to_postal");
        Variable("8003", "alnum", 30, "asset_id");
        Variable("8004", "alnum", 30, "asset_id");
        Fixed("8005", "numeric", 6, "price_per_unit");

        // Measures: the family (three digits) followed by the number of decimals, with a value of six digits.
        (string Family, string Key, string Unit)[] measures =
        [
            ("310", "net_weight_kg", "kg"), ("311", "length_m", "m"), ("312", "width_m", "m"), ("313", "height_m", "m"),
            ("314", "area_m2", "m2"), ("315", "net_volume_l", "l"), ("316", "net_volume_m3", "m3"),
            ("320", "net_weight_lb", "lb"), ("330", "gross_weight_kg", "kg"), ("331", "length_m_logistic", "m"),
            ("332", "width_m_logistic", "m"), ("333", "height_m_logistic", "m"), ("334", "area_m2_logistic", "m2"),
            ("335", "gross_volume_l", "l"), ("336", "gross_volume_m3", "m3"), ("340", "gross_weight_lb", "lb"),
        ];
        foreach (var (family, key, unit) in measures)
        {
            for (var decimals = 0; decimals <= 5; decimals++)
            {
                map[family + decimals.ToString(CultureInfo.InvariantCulture)] = new Gs1Definition("measure", 6, 6, key, unit);
            }
        }

        // Company internal identifiers: 90 is up to 30 characters, 91 to 99 up to 90.
        for (var ai = 90; ai <= 99; ai++)
        {
            var code = ai.ToString(CultureInfo.InvariantCulture);
            Variable(code, "alnum", ai == 90 ? 30 : 90, "internal_" + code);
        }

        return map;
    }
}
