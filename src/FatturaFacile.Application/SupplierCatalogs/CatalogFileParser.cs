// <copyright file="CatalogFileParser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Xml;
using System.Xml.Linq;
using FatturaFacile.Domain.SupplierCatalogs;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Reads the articles of the supported price list formats.</summary>
public static class CatalogFileParser
{
    private static readonly (string Name, int Width)[] MetelLayout =
    [
        ("brand_code", 3), ("product_code", 20), ("ean", 13), ("description", 40), ("unit", 2), ("moq", 7),
        ("multiplier", 4), ("list_price", 12), ("discount_family", 10), ("status", 1), ("lead_time", 3),
    ];

    private static readonly (string Name, int Width)[] DiscountLayout =
    [
        ("brand_code", 3), ("family", 10), ("description", 40), ("discount_1", 6), ("discount_2", 6), ("discount_3", 6), ("valid_from", 8),
    ];

    private static readonly HashSet<string> ArticleElements = new(StringComparer.Ordinal) { "ARTICLE", "PRODUCT" };

    private static readonly HashSet<string> PriceElements = new(StringComparer.Ordinal) { "ARTICLE_PRICE", "PRODUCT_PRICE" };

    private static readonly Dictionary<string, string[]> Aliases = new(StringComparer.Ordinal)
    {
        ["supplier_sku"] = ["supplier_sku", "sku", "codice", "artikelnummer", "article", "code"],
        ["manufacturer_code"] = ["manufacturer_code", "mpn", "codice_produttore", "herstellernummer"],
        ["manufacturer_name"] = ["manufacturer_name", "manufacturer", "produttore", "hersteller", "marca"],
        ["ean_gtin"] = ["ean_gtin", "ean", "gtin"],
        ["short_description"] = ["short_description", "description", "descrizione", "bezeichnung", "kurztext"],
        ["long_description"] = ["long_description", "langtext"],
        ["unit_of_measure"] = ["unit_of_measure", "unit", "um", "einheit"],
        ["moq"] = ["moq", "minimum_order", "mindestbestellmenge"],
        ["order_multiple"] = ["order_multiple", "multiple"],
        ["price_unit"] = ["price_unit", "price_unit_multiplier", "preiseinheit"],
        ["list_price"] = ["list_price", "price", "prezzo", "preis", "bruttopreis"],
        ["net_price"] = ["net_price", "prezzo_netto", "nettopreis"],
        ["discount_family_code"] = ["discount_family_code", "discount_family", "famiglia", "rabattgruppe"],
        ["merchandise_group_code"] = ["merchandise_group_code", "merchandise_group", "warengruppe"],
        ["etim_class_code"] = ["etim_class_code", "etim_class"],
        ["lead_time_days"] = ["lead_time_days", "lead_time", "lieferzeit"],
        ["vat_rate"] = ["vat_rate", "vat", "iva", "mwst"],
    };

    /// <summary>Runs the parse operation.</summary>
    /// <param name="format">The format.</param>
    /// <param name="text">The text.</param>
    /// <param name="options">The options.</param>
    /// <param name="errors">The errors.</param>
    /// <returns>The result of the parse operation.</returns>
    public static IReadOnlyList<CatalogRecord> Parse(string format, string text, CatalogParseOptions options, ICollection<CatalogRowError> errors)
    {
        ArgumentNullException.ThrowIfNull(format);
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(errors);
        return text.TrimStart() is ['<', ..]
            ? BmeCat(text, errors)
            : format switch
            {
                CatalogVocabulary.FormatMetel => Metel(text, options, errors),
                CatalogVocabulary.FormatDatanorm4 or CatalogVocabulary.FormatDatanorm5 => Datanorm(text, options, errors),
                _ => Delimited(text, options, errors),
            };
    }

    /// <summary>Runs the parse discounts operation.</summary>
    /// <param name="text">The text.</param>
    /// <param name="options">The options.</param>
    /// <param name="errors">The errors.</param>
    /// <returns>The result of the parse discounts operation.</returns>
    public static IReadOnlyList<DiscountRecord> ParseDiscounts(string text, CatalogParseOptions options, ICollection<CatalogRowError> errors)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(errors);
        var records = new List<DiscountRecord>();
        var lines = CatalogTextReader.Lines(text);
        var layout = Layout(options, DiscountLayout);
        var delimiter = lines.Count > 0 ? CatalogTextReader.Delimiter(lines[0], 3) : null;
        for (var i = 0; i < lines.Count; i++)
        {
            var fields = Fields(lines[i], delimiter, layout);
            var family = CatalogTextReader.Text(fields.GetValueOrDefault("family"), 40);
            var first = CatalogTextReader.Number(fields.GetValueOrDefault("discount_1"), 2);
            if (family is null || first is not { } discount)
            {
                if (i > 0)
                {
                    errors.Add(new CatalogRowError(i + 1, "invalid_discount_record"));
                }

                continue;
            }

            var second = CatalogTextReader.Number(fields.GetValueOrDefault("discount_2"), 2) ?? 0m;
            var third = CatalogTextReader.Number(fields.GetValueOrDefault("discount_3"), 2) ?? 0m;
            if (new[] { discount, second, third }.Any(d => d is < 0m or > 100m))
            {
                errors.Add(new CatalogRowError(i + 1, "discount_out_of_range"));
                continue;
            }

            var brand = CatalogTextReader.Text(fields.GetValueOrDefault("brand_code"), 20);
            records.Add(new DiscountRecord(
                brand is null ? family : brand + ":" + family,
                CatalogTextReader.Text(fields.GetValueOrDefault("description"), 255),
                discount,
                second,
                third,
                CatalogTextReader.Date(fields.GetValueOrDefault("valid_from"))));
        }

        return records;
    }

    private static (string Name, int Width)[] Layout(CatalogParseOptions options, (string Name, int Width)[] fallback)
    {
        var custom = options.Layout?
            .Where(f => f.Count == 2 && f[0].ValueKind == System.Text.Json.JsonValueKind.String && f[1].ValueKind == System.Text.Json.JsonValueKind.Number)
            .Select(f => (f[0].GetString()!, Math.Max(1, f[1].TryGetInt32(out var width) ? width : 1)))
            .ToArray();
        return custom is { Length: > 0 } ? custom : fallback;
    }

    private static Dictionary<string, string> Fields(string line, char? delimiter, (string Name, int Width)[] layout)
    {
        var fields = new Dictionary<string, string>(StringComparer.Ordinal);
        if (delimiter is { } d)
        {
            var cells = CatalogTextReader.Split(line, d);
            for (var i = 0; i < layout.Length && i < cells.Count; i++)
            {
                fields[layout[i].Name] = cells[i];
            }

            return fields;
        }

        var offset = 0;
        foreach (var (name, width) in layout)
        {
            if (offset >= line.Length)
            {
                break;
            }

            fields[name] = line.Substring(offset, Math.Min(width, line.Length - offset)).Trim();
            offset += width;
        }

        return fields;
    }

    private static List<CatalogRecord> Metel(string text, CatalogParseOptions options, ICollection<CatalogRowError> errors)
    {
        var records = new List<CatalogRecord>();
        var lines = CatalogTextReader.Lines(text);
        var layout = Layout(options, MetelLayout);
        var delimiter = lines.Count > 0 ? CatalogTextReader.Delimiter(lines[0], 5) : null;
        for (var i = 0; i < lines.Count; i++)
        {
            var fields = Fields(lines[i], delimiter, layout);
            var price = CatalogTextReader.Number(fields.GetValueOrDefault("list_price"), options.PriceDecimals ?? 2);
            var code = CatalogTextReader.Text(fields.GetValueOrDefault("product_code"), 80);
            if (price is not { } value || value < 0m || code is null)
            {
                if (i > 1)
                {
                    errors.Add(new CatalogRowError(i + 1, code is null ? "missing_product_code" : "invalid_price"));
                }

                continue;
            }

            var brand = CatalogTextReader.Text(fields.GetValueOrDefault("brand_code"), 120);
            records.Add(new CatalogRecord
            {
                Sku = CatalogTextReader.Text(brand is null ? code : brand + "-" + code, 80)!,
                ManufacturerCode = code,
                ManufacturerName = brand,
                Ean = fields.GetValueOrDefault("ean"),
                Description = CatalogTextReader.Text(fields.GetValueOrDefault("description"), 500),
                Unit = CatalogTextReader.Text(fields.GetValueOrDefault("unit"), 20),
                Moq = CatalogTextReader.Number(fields.GetValueOrDefault("moq"), 0),
                Multiplier = CatalogTextReader.PriceUnit(fields.GetValueOrDefault("multiplier")),
                ListPrice = value,
                DiscountFamily = CatalogTextReader.Text(fields.GetValueOrDefault("discount_family"), 40),
                Availability = (fields.GetValueOrDefault("status") ?? string.Empty).ToUpperInvariant() switch
                {
                    "F" or "X" or "D" => CatalogVocabulary.Discontinued,
                    "S" or "W" => "suspended",
                    "N" => "new",
                    _ => "available",
                },
                LeadTimeDays = (int?)CatalogTextReader.Number(fields.GetValueOrDefault("lead_time"), 0),
            });
        }

        return records;
    }

    private static List<CatalogRecord> Datanorm(string text, CatalogParseOptions options, ICollection<CatalogRowError> errors)
    {
        var records = new List<CatalogRecord>();
        var lines = CatalogTextReader.Lines(text);
        var units = new[] { 1, 10, 100, 1000 };
        for (var i = 0; i < lines.Count; i++)
        {
            var cells = CatalogTextReader.Split(lines[i], ';');
            if (!string.Equals(cells[0], "A", StringComparison.Ordinal) && !string.Equals(cells[0], "B", StringComparison.Ordinal))
            {
                continue;
            }

            if (cells.Count < 9 || string.Equals(cells[0], "B", StringComparison.Ordinal))
            {
                if (cells.Count < 9 && string.Equals(cells[0], "A", StringComparison.Ordinal))
                {
                    errors.Add(new CatalogRowError(i + 1, "invalid_record"));
                }

                continue;
            }

            var price = CatalogTextReader.Number(cells[8], options.PriceDecimals ?? 2);
            var sku = CatalogTextReader.Text(cells[2], 80);
            if (price is not { } value || value < 0m || sku is null)
            {
                errors.Add(new CatalogRowError(i + 1, "invalid_price"));
                continue;
            }

            var unit = (int)(CatalogTextReader.Number(cells[7], 0) ?? 0m);
            records.Add(new CatalogRecord
            {
                Sku = sku,
                Description = CatalogTextReader.Text(cells[4] + " " + cells[5], 500),
                IsNetPrice = string.Equals(cells[6], "2", StringComparison.Ordinal),
                Multiplier = unit is >= 0 and <= 3 ? units[unit] : 1,
                ListPrice = value,
                DiscountFamily = cells.Count > 9 ? CatalogTextReader.Text(cells[9], 40) : null,
                MerchandiseGroup = cells.Count > 10 ? CatalogTextReader.Text(cells[10], 40) : null,
                Unit = cells.Count > 12 ? CatalogTextReader.Text(cells[12], 20) : null,
                Ean = cells.Count > 13 ? cells[13] : null,
            });
        }

        return records;
    }

    private static List<CatalogRecord> Delimited(string text, CatalogParseOptions options, ICollection<CatalogRowError> errors)
    {
        var records = new List<CatalogRecord>();
        var lines = CatalogTextReader.Lines(text);
        if (lines.Count == 0)
        {
            return records;
        }

        var delimiter = string.IsNullOrEmpty(options.Delimiter) ? CatalogTextReader.Delimiter(lines[0], 1) ?? ';' : options.Delimiter[0];
        var header = CatalogTextReader.Split(lines[0], delimiter).Select(h => h.Trim().ToUpperInvariant()).ToList();
        var index = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var (field, aliases) in Aliases)
        {
            var names = options.Columns is not null && options.Columns.TryGetValue(field, out var mapped) ? [mapped] : aliases;
            var position = names.Select(name => header.IndexOf(name.Trim().ToUpperInvariant())).FirstOrDefault(p => p >= 0, -1);
            if (position >= 0)
            {
                index[field] = position;
            }
        }

        if (!index.ContainsKey("supplier_sku") || (!index.ContainsKey("list_price") && !index.ContainsKey("net_price")))
        {
            errors.Add(new CatalogRowError(1, "missing_columns"));
            return records;
        }

        for (var i = 1; i < lines.Count; i++)
        {
            var cells = CatalogTextReader.Split(lines[i], delimiter);
            string? Cell(string field) => index.TryGetValue(field, out var p) && p < cells.Count ? cells[p] : null;
            var sku = CatalogTextReader.Text(Cell("supplier_sku"), 80);
            var net = CatalogTextReader.Number(Cell("net_price"), options.PriceDecimals ?? 0);
            var price = CatalogTextReader.Number(Cell("list_price"), options.PriceDecimals ?? 0) ?? net;
            if (sku is null || price is not { } value || value < 0m)
            {
                errors.Add(new CatalogRowError(i + 1, sku is null ? "missing_product_code" : "invalid_price"));
                continue;
            }

            records.Add(new CatalogRecord
            {
                Sku = sku,
                ManufacturerCode = CatalogTextReader.Text(Cell("manufacturer_code"), 80),
                ManufacturerName = CatalogTextReader.Text(Cell("manufacturer_name"), 120),
                Ean = Cell("ean_gtin"),
                Description = CatalogTextReader.Text(Cell("short_description"), 500),
                LongDescription = CatalogTextReader.Text(Cell("long_description"), 4000),
                Unit = CatalogTextReader.Text(Cell("unit_of_measure"), 20),
                Moq = CatalogTextReader.Number(Cell("moq"), 0),
                OrderMultiple = CatalogTextReader.Number(Cell("order_multiple"), 0),
                Multiplier = CatalogTextReader.PriceUnit(Cell("price_unit")),
                ListPrice = net ?? value,
                IsNetPrice = net is not null,
                DiscountFamily = CatalogTextReader.Text(Cell("discount_family_code"), 40),
                MerchandiseGroup = CatalogTextReader.Text(Cell("merchandise_group_code"), 40),
                EtimClass = CatalogTextReader.Text(Cell("etim_class_code"), 20)?.ToUpperInvariant(),
                LeadTimeDays = (int?)CatalogTextReader.Number(Cell("lead_time_days"), 0),
                VatRate = CatalogTextReader.Number(Cell("vat_rate"), 0),
            });
        }

        return records;
    }

    private static List<CatalogRecord> BmeCat(string text, ICollection<CatalogRowError> errors)
    {
        var records = new List<CatalogRecord>();
        XDocument document;
        try
        {
            using var input = new StringReader(text);
            using var reader = XmlReader.Create(input, new XmlReaderSettings { DtdProcessing = DtdProcessing.Ignore, XmlResolver = null });
            document = XDocument.Load(reader);
        }
        catch (XmlException exception)
        {
            errors.Add(new CatalogRowError(exception.LineNumber, "invalid_xml"));
            return records;
        }

        var position = 0;
        foreach (var article in document.Descendants().Where(e => ArticleElements.Contains(e.Name.LocalName)))
        {
            position++;
            string? Value(params string[] names) => article.Descendants().FirstOrDefault(e => names.Contains(e.Name.LocalName, StringComparer.Ordinal))?.Value;
            var sku = CatalogTextReader.Text(Value("SUPPLIER_AID", "SUPPLIER_PID"), 80);
            var price = CatalogTextReader.Number(Value("PRICE_AMOUNT"), 0);
            if (sku is null || price is not { } value || value < 0m)
            {
                errors.Add(new CatalogRowError(position, sku is null ? "missing_product_code" : "invalid_price"));
                continue;
            }

            var net = article.Descendants()
                .Any(e => PriceElements.Contains(e.Name.LocalName) && ((string?)e.Attribute("price_type"))?.StartsWith("net", StringComparison.Ordinal) == true);
            records.Add(new CatalogRecord
            {
                Sku = sku,
                ManufacturerCode = CatalogTextReader.Text(Value("MANUFACTURER_AID", "MANUFACTURER_PID"), 80),
                ManufacturerName = CatalogTextReader.Text(Value("MANUFACTURER_NAME"), 120),
                Ean = Value("EAN", "INTERNATIONAL_PID"),
                Description = CatalogTextReader.Text(Value("DESCRIPTION_SHORT"), 500),
                LongDescription = CatalogTextReader.Text(Value("DESCRIPTION_LONG"), 4000),
                Unit = CatalogTextReader.Text(Value("ORDER_UNIT"), 20),
                Moq = CatalogTextReader.Number(Value("QUANTITY_MIN"), 0),
                OrderMultiple = CatalogTextReader.Number(Value("QUANTITY_INTERVAL"), 0),
                Multiplier = CatalogTextReader.PriceUnit(Value("PRICE_QUANTITY")),
                ListPrice = value,
                IsNetPrice = net,
                EtimClass = CatalogTextReader.Text(Value("REFERENCE_FEATURE_GROUP_ID"), 20),
                EtimVersion = CatalogTextReader.Text(Value("REFERENCE_FEATURE_SYSTEM_NAME"), 20),
                LeadTimeDays = (int?)CatalogTextReader.Number(Value("DELIVERY_TIME"), 0),
            });
        }

        return records;
    }
}
